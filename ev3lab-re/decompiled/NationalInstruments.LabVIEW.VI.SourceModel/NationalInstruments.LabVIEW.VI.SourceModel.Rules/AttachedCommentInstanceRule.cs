using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel.Rules;

public class AttachedCommentInstanceRule : InstanceRule
{
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public override TransactionResultStatus Execute(List<TransactionItem> transactions, TransactionContext context)
	{
		List<TransactionResultStatus> list = new List<TransactionResultStatus>();
		if (context.CurrentItemsForRuleExecution.OfType<PropertyTransactionItem>().Any((PropertyTransactionItem t) => t.TargetElement == RegisteringElement && t.PropertyName == "Bounds"))
		{
			return TransactionResultStatus.Success;
		}
		foreach (TransactionItem transaction in transactions)
		{
			list.Add(Execute(transaction, context));
		}
		return context.TransactionHelper.GetEffectiveResult(list);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "context", Justification = "TODO")]
	private TransactionResultStatus Execute(TransactionItem transaction, TransactionContext context)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		Comment comment = (Comment)RegisteringElement;
		Element targetElement = TargetElement;
		ParentChildTransactionItem parentChildTransactionItem = transaction as ParentChildTransactionItem;
		if (transaction is PropertyTransactionItem { PropertyName: "Bounds" } propertyTransactionItem)
		{
			if (propertyTransactionItem.TargetElement == targetElement)
			{
				if (comment.AttachStyle == CommentAttachStyle.Relative)
				{
					Rect rect = (Rect)propertyTransactionItem.OldValue;
					Rect bounds = comment.AttachedTo.Bounds;
					double num = bounds.X - rect.X;
					double num2 = bounds.Y - rect.Y;
					if (bounds.Size() != rect.Size())
					{
						if (comment.Left >= rect.Right)
						{
							if (bounds.Left == rect.Left)
							{
								num = bounds.Width - rect.Width;
							}
							else if (bounds.Right == rect.Right)
							{
								num = 0.0;
							}
						}
						if (comment.Top >= rect.Bottom)
						{
							if (bounds.Top == rect.Top)
							{
								num2 = bounds.Height - rect.Height;
							}
							else if (bounds.Bottom == rect.Bottom)
							{
								num2 = 0.0;
							}
						}
					}
					comment.Left += num;
					comment.Top += num2;
				}
				comment.AttachedToBoundsChanged();
			}
			else if (((Element)propertyTransactionItem.TargetElement).IsAncestorOf(targetElement))
			{
				comment.AttachedToBoundsChanged();
			}
		}
		if (parentChildTransactionItem != null)
		{
			if (parentChildTransactionItem.ChangeType == ParentChildChangeType.Remove)
			{
				Element element = parentChildTransactionItem.TargetElement as Element;
				if ((element == targetElement || element.IsAncestorOf(targetElement)) && !element.HasParent)
				{
					comment.AttachedTo = null;
				}
			}
			else if (parentChildTransactionItem.TargetElement == targetElement && comment.AttachStyle == CommentAttachStyle.Relative && targetElement.Parent != comment.Parent)
			{
				targetElement.Parent.Children.Add(comment);
			}
		}
		return TransactionResultStatus.Success;
	}
}
