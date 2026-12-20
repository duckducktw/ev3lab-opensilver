using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.SourceModel.Modeling;

public class WiringBatchRule : ModelBatchRule
{
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public override TransactionResultStatus Execute(List<TransactionItem> transactionItems, TransactionContext context)
	{
		List<TransactionResultStatus> list = new List<TransactionResultStatus>();
		list.Add(HandleWires(transactionItems, context));
		return context.TransactionHelper.GetEffectiveResult(list);
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Thereisnospecifictypeofexceptionthrown")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private TransactionResultStatus HandleWires(List<TransactionItem> transactionItems, TransactionContext context)
	{
		TransactionResultStatus result = TransactionResultStatus.Success;
		IEnumerable<ParentChildChange<BorderNode, Structure>> source = from c in transactionItems.ChildMoveChanges<BorderNode, Structure>()
			where c.Child.Connected
			select c;
		if (source.Any())
		{
			return TransactionResultStatus.FatalError;
		}
		IEnumerable<ParentChildChange<Node, Diagram>> enumerable = from c in transactionItems.ChildMoveChanges<Node, Diagram>()
			where c.Child.Connected
			select c;
		if (enumerable.Any())
		{
			IEnumerable<ParentChildChange<Wire, Diagram>> enumerable2 = transactionItems.ChildMoveChanges<Wire, Diagram>();
			IEnumerable<Diagram> source2 = enumerable.Select((ParentChildChange<Node, Diagram> n) => n.NewParent).Concat(enumerable2.Select((ParentChildChange<Wire, Diagram> c) => c.NewParent)).Distinct();
			if (source2.Count() != 1)
			{
				return TransactionResultStatus.FatalError;
			}
			WiringOperations.ParentWires(enumerable, enumerable2);
			IEnumerable<BoundsChange<Node>> source3 = transactionItems.BoundsChanges<Node>();
			IEnumerable<Node> nodesThatHaveChangedParents = enumerable.Select((ParentChildChange<Node, Diagram> c) => c.Child);
			IEnumerable<BoundsChange<Node>> source4 = source3.Where((BoundsChange<Node> c) => !nodesThatHaveChangedParents.Contains(c.TargetElement));
			if (source4.Any())
			{
				WiringOperations.ShapeWires(source4.Select((BoundsChange<Node> c) =>
				{
					//IL_0007: Unknown result type (might be due to invalid IL or missing references)
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					return new BoundsChange<IWireShapingElement>(c.TargetElement, c.OldBounds, c.NewBounds, c.TransactionItem);
				}));
			}
		}
		else
		{
			try
			{
				IEnumerable<WiringTransactionTag> source5 = context.ParentTransaction.Tags.OfType<WiringTransactionTag>();
				if (!source5.Where((WiringTransactionTag t) => t.WiringTransaction == WiringTransaction.StartWiring).Any() || source5.Where((WiringTransactionTag t) => t.WiringTransaction == WiringTransaction.ForceShapingAlways).Any())
				{
					WiringOperations.ShapeWires(transactionItems.BoundsChanges<IWireShapingElement>());
				}
			}
			catch
			{
				return TransactionResultStatus.FatalError;
			}
		}
		return result;
	}
}
