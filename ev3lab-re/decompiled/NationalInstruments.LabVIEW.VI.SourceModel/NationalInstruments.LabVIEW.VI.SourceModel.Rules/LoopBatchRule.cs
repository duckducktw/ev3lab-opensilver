using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel.Rules;

public class LoopBatchRule : ModelBatchRule
{
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public override TransactionResultStatus Execute(List<TransactionItem> transactions, TransactionContext context)
	{
		List<TransactionResultStatus> list = new List<TransactionResultStatus>();
		list.Add(HandleWhileLoops(transactions, context));
		list.Add(HandleForLoops(transactions, context));
		list.Add(HandleLoopBuiltins(transactions, context));
		CoreBatchRule.HandleBorderNodeChanges<Loop>(transactions, context);
		return context.TransactionHelper.GetEffectiveResult(list);
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private TransactionResultStatus HandleLoopBuiltins(List<TransactionItem> transactions, TransactionContext context)
	{
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<ParentChildTransactionItem> source = from t in transactions.OfType<ParentChildTransactionItem>()
			where t.TargetElement is LoopCondition && t.AnyParent is Structure && t.ChangeType == ParentChildChangeType.Remove
			select t;
		if (source.Any())
		{
			ReportLoopBuiltInDeleteFailure(source.First(), context);
			return TransactionResultStatus.FatalError;
		}
		IEnumerable<ParentChildTransactionItem> enumerable = from t in transactions.OfType<ParentChildTransactionItem>()
			where t.TargetElement is LoopBuiltIn && t.ChangeType == ParentChildChangeType.Remove
			select t;
		using (IEnumerator<ParentChildTransactionItem> enumerator = enumerable.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				ParentChildTransactionItem current = enumerator.Current;
				ReportLoopBuiltInDeleteFailure(current, context);
				return TransactionResultStatus.FatalError;
			}
		}
		IEnumerable<PropertyTransactionItem> enumerable2 = from t in transactions.OfType<PropertyTransactionItem>()
			where t.TargetElement is LeftShiftRegister && t.PropertyName == "Bounds"
			select t;
		foreach (PropertyTransactionItem item in enumerable2)
		{
			LeftShiftRegister leftShiftRegister = item.TargetElement as LeftShiftRegister;
			leftShiftRegister.RightShiftRegister.Top = leftShiftRegister.Top;
		}
		IEnumerable<ParentChildTransactionItem> enumerable3 = from t in transactions.OfType<ParentChildTransactionItem>()
			where t.TargetElement is Loop && t.ChangeType == ParentChildChangeType.Insert && context.ParentTransaction.GetTag("ParseTransaction") == null
			select t;
		foreach (ParentChildTransactionItem item2 in enumerable3)
		{
			Loop loop = (Loop)item2.TargetElement;
			if (loop.Condition != null)
			{
				LoopCondition.MoveToDefaultLocation(loop);
			}
			if (context.ParentTransaction.GetTag(Loop.ReplaceTag) == null)
			{
				LoopIteration.MoveToDefaultLocation(loop);
			}
		}
		IEnumerable<BoundsChange<Loop>> enumerable4 = transactions.BoundsChanges<Loop>();
		foreach (BoundsChange<Loop> item3 in enumerable4)
		{
			Rect oldBounds = item3.OldBounds;
			Rect newBounds = item3.NewBounds;
			if (!item3.IsResize)
			{
				continue;
			}
			Loop targetElement = item3.TargetElement;
			if (context.ParentTransaction.GetTag(Loop.ReplaceTag) != null)
			{
				continue;
			}
			double num = newBounds.Left - oldBounds.Left;
			double num2 = newBounds.Top - oldBounds.Top;
			double num3 = newBounds.Bottom - oldBounds.Bottom;
			double num4 = newBounds.Right - oldBounds.Right;
			double num5 = targetElement.NestedDiagram.Width - 14.0;
			double num6 = targetElement.NestedDiagram.Height - 14.0;
			foreach (BorderNode borderNode in targetElement.BorderNodes)
			{
				if (!(borderNode is LoopCount))
				{
					if (BorderNode.GetBorderNodeDockingAxis(borderNode.Docking) == BorderNodeDockingAxis.Horizontal)
					{
						borderNode.Left -= num;
					}
					else
					{
						borderNode.Top -= num2;
					}
					borderNode.EnsureDocking();
				}
			}
			LoopCondition condition = targetElement.Condition;
			if (condition != null)
			{
				bool flag = transactions.BoundsChanges<LoopCondition>().Any((BoundsChange<LoopCondition> local) => local.TargetElement == condition);
				condition.Left -= num;
				condition.Top -= num2;
				if (condition.Terminals[0].Connected)
				{
					if (condition.Left < 0.0 || condition.Left > num5 || condition.Top < 0.0 || condition.Top > num6)
					{
						return TransactionResultStatus.FatalError;
					}
				}
				else if (!flag)
				{
					condition.Left += num4;
					condition.Top += num3;
				}
				condition.EnsureView();
			}
			LoopIteration iteration = targetElement.Iteration;
			if (iteration == null)
			{
				continue;
			}
			bool flag2 = transactions.BoundsChanges<LoopIteration>().Any((BoundsChange<LoopIteration> local) => local.TargetElement == iteration);
			iteration.Top -= num2;
			if (iteration.Terminals[0].Connected)
			{
				iteration.Left -= num;
				if (iteration.Left < 0.0 || iteration.Left > num5 || iteration.Top < 0.0 || iteration.Top > num6)
				{
					return TransactionResultStatus.FatalError;
				}
			}
			else if (!flag2)
			{
				iteration.Top += num3;
			}
			iteration.EnsureView();
		}
		return TransactionResultStatus.Success;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void ReportLoopBuiltInDeleteFailure(ParentChildTransactionItem item, TransactionContext context)
	{
		List<string> list = new List<string>();
		list.Add(item.TargetElement.GetType().ToString());
		list.Add(item.OldParent.Parent.GetType().ToString());
		Message message = new Message(item.TargetElement as Element, MessageSeverity.Error, "LabVIEWRules", 0, list.ToArray());
		context.ReportMessage(message, item);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "transactions", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "context", Justification = "TODO")]
	private TransactionResultStatus HandleForLoops(List<TransactionItem> transactions, TransactionContext context)
	{
		return TransactionResultStatus.Success;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "context", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "transactions", Justification = "TODO")]
	private TransactionResultStatus HandleWhileLoops(List<TransactionItem> transactions, TransactionContext context)
	{
		return TransactionResultStatus.Success;
	}
}
