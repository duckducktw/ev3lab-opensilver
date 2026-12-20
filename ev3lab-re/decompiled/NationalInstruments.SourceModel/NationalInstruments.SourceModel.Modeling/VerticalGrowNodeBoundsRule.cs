using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling;

public class VerticalGrowNodeBoundsRule : ModelBatchRule
{
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public override TransactionResultStatus Execute(List<TransactionItem> transactions, TransactionContext context)
	{
		List<TransactionResultStatus> list = new List<TransactionResultStatus>();
		IEnumerable<PropertyTransactionItem> transactionItems = from t in transactions.OfType<PropertyTransactionItem>()
			where t.TargetElement is IViewVerticalGrowNode
			select t;
		list.Add(HandleBoundsChange(transactionItems, context));
		return context.TransactionHelper.GetEffectiveResult(list);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "context", Justification = "TODO")]
	private TransactionResultStatus HandleBoundsChange(IEnumerable<PropertyTransactionItem> transactionItems, TransactionContext context)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<PropertyTransactionItem> enumerable = transactionItems.Where((PropertyTransactionItem t) => t.PropertyName == "Bounds" && t.InitiatingRule != this);
		foreach (PropertyTransactionItem item in enumerable)
		{
			if (item.TargetElement is IViewVerticalGrowNode viewVerticalGrowNode)
			{
				if (!EnsureChunkCount(viewVerticalGrowNode))
				{
					return TransactionResultStatus.FatalError;
				}
				Rect val = (Rect)item.OldValue;
				Rect val2 = (Rect)item.NewValue;
				double num = val.Height - val2.Height;
				bool flag = val.Top != val2.Top && num != 0.0;
				int num2 = (int)((val2.Height - viewVerticalGrowNode.TopMargin - viewVerticalGrowNode.BottomMargin) / viewVerticalGrowNode.VerticalChunkHeight);
				Rect bounds = viewVerticalGrowNode.Bounds;
				if (num2 != viewVerticalGrowNode.VerticalChunkCount && num2 >= viewVerticalGrowNode.MinVerticalChunkCount)
				{
					GrowNodeResizeDirection direction = (flag ? GrowNodeResizeDirection.Top : GrowNodeResizeDirection.Bottom);
					viewVerticalGrowNode.SetVerticalChunkCount(num2, direction);
				}
				viewVerticalGrowNode.RecalculateNodeHeight();
				if (flag)
				{
					double top = viewVerticalGrowNode.Top;
					double bottom = bounds.Bottom;
					Rect bounds2 = viewVerticalGrowNode.Bounds;
					viewVerticalGrowNode.Top = top + (bottom - bounds2.Bottom);
				}
				if (!EnsureChunkCount(viewVerticalGrowNode))
				{
					return TransactionResultStatus.FatalError;
				}
			}
		}
		return TransactionResultStatus.Success;
	}

	private static bool EnsureChunkCount(IVerticalGrowNode growNode)
	{
		int num = growNode.VerticalChunkCount * growNode.TerminalsPerVerticalChunk + growNode.FixedTerminalCount;
		int count = (growNode as Node).Terminals.Count;
		if (num != count)
		{
			return false;
		}
		return true;
	}
}
