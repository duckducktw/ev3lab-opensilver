using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling;

public static class TransactionItemEnumerableExtensions
{
	[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "Themethodisparameterizedonthereturntype")]
	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public static IEnumerable<BoundsChange<T>> BoundsChanges<T>(this IEnumerable<TransactionItem> transactionItems) where T : class
	{
		return (from t in transactionItems.OfType<PropertyTransactionItem>()
			where t.TargetElement is T && t.PropertyName == "Bounds"
			select t).Select((PropertyTransactionItem t) =>
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			return new BoundsChange<T>(t.TargetElement as T, (Rect)t.OldValue, (Rect)t.NewValue, t);
		});
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "Thederivedismoreexpressiveforwhatisneeded")]
	[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "The method is parameterized on the return type")]
	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public static IEnumerable<PropertyChange<T, TValue>> PropertyChanges<T, TValue>(this IEnumerable<TransactionItem> transactionItems, Expression<Func<T, TValue>> action) where T : Element
	{
		if (action.Body.NodeType != ExpressionType.MemberAccess)
		{
			throw new ArgumentException("Lambda must be a property invoke", "action");
		}
		MemberExpression member = (MemberExpression)action.Body;
		return from t in transactionItems.OfType<PropertyTransactionItem>()
			where t.TargetElement is T && (t.PropertyType.IsAssignableFrom(typeof(TValue)) || t.PropertyType.IsSubclassOf(typeof(TValue))) && t.PropertyName == member.Member.Name
			select new PropertyChange<T, TValue>((T)t.TargetElement, (TValue)t.OldValue, (TValue)t.NewValue);
	}

	[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "Themethodisparameterizedonthereturntype")]
	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public static IEnumerable<ParentChildChange<TChild, TParent>> ParentChanges<TChild, TParent>(this IEnumerable<TransactionItem> transactionItems) where TChild : Element where TParent : Element
	{
		return from t in transactionItems.OfType<ParentChildTransactionItem>()
			where t.TargetElement is TChild && (t.OldParent == null || t.OldParent is TParent) && (t.NewParent == null || t.NewParent is TParent)
			select new ParentChildChange<TChild, TParent>((TChild)t.TargetElement, t.OldParent as TParent, t.NewParent as TParent);
	}

	[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "The method is parameterized on the return type")]
	public static IEnumerable<TChild> ChildRemoveChanges<TChild, TParent>(this IEnumerable<TransactionItem> transactionItems) where TChild : Element where TParent : Element
	{
		return from t in transactionItems.OfType<ParentChildTransactionItem>()
			where t.TargetElement is TChild && t.ChangeType == ParentChildChangeType.Remove && t.OldParent is TParent
			select t.TargetElement as TChild;
	}

	[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "The method is parameterized on the return type")]
	public static IEnumerable<TChild> ChildInsertChanges<TChild, TParent>(this IEnumerable<TransactionItem> transactionItems) where TChild : Element where TParent : Element
	{
		return from t in transactionItems.OfType<ParentChildTransactionItem>()
			where t.TargetElement is TChild && t.ChangeType == ParentChildChangeType.Insert && t.NewParent is TParent
			select t.TargetElement as TChild;
	}

	[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "Themethodisparameterizedonthereturntype")]
	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public static IEnumerable<ParentChildChange<TChild, TParent>> ChildMoveChanges<TChild, TParent>(this IEnumerable<TransactionItem> transactionItems) where TChild : Element where TParent : Element
	{
		IEnumerable<ParentChildChange<TChild, TParent>> source = transactionItems.ParentChanges<TChild, TParent>();
		IEnumerable<IGrouping<TChild, ParentChildChange<TChild, TParent>>> source2 = from c in source
			group c by c.Child;
		IEnumerable<ParentChildChange<TChild, TParent>> second = from g in source2
			where g.Count() == 2 && g.First().ChangeType == ParentChildChangeType.Remove && g.First().OldParent != null && g.Last().ChangeType == ParentChildChangeType.Insert && g.Last().NewParent != null && g.First().OldParent != g.Last().NewParent
			select new ParentChildChange<TChild, TParent>(g.Key, g.First().OldParent, g.Last().NewParent);
		IEnumerable<ParentChildChange<TChild, TParent>> first = from g in source2
			where g.Count() == 1 && g.Single().ChangeType == ParentChildChangeType.Move && g.Single().NewParent != g.Single().OldParent
			select g.Single();
		return first.Concat(second);
	}

	public static ParentChildTransactionItem FindInsertMatch(this IEnumerable<TransactionItem> items, ParentChildTransactionItem removeItem)
	{
		if (removeItem.ChangeType == ParentChildChangeType.Remove)
		{
			IEnumerable<TransactionItem> source = items.SkipWhile((TransactionItem item) => item != removeItem);
			return source.OfType<ParentChildTransactionItem>().FirstOrDefault((ParentChildTransactionItem insertItem) => insertItem.ChangeType == ParentChildChangeType.Insert && insertItem.NewParent == removeItem.OldParent && insertItem.NewChildIndex == removeItem.OldChildIndex);
		}
		return null;
	}
}
