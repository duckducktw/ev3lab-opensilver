using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel.Rules;

[PartCreationPolicy(CreationPolicy.NonShared)]
[Export(typeof(ModelBatchRule))]
[ExportMetadata("ModelName", "VirtualInstrument")]
public class ConfigurableWhileLoopRule : ModelBatchRule
{
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public override TransactionResultStatus Execute(List<TransactionItem> transactions, TransactionContext context)
	{
		HandleBuiltInMethodLockingAndMovement(transactions);
		HandleBuiltInMethodInitialPositioning(transactions, context);
		return TransactionResultStatus.Success;
	}

	private static void HandleBuiltInMethodInitialPositioning(List<TransactionItem> transactions, TransactionContext context)
	{
		IEnumerable<ParentChildTransactionItem> enumerable = from t in transactions.OfType<ParentChildTransactionItem>()
			where t.TargetElement is ConfigurableWhileLoop && t.ChangeType == ParentChildChangeType.Insert && context.ParentTransaction.GetTag("ParseTransaction") == null
			select t;
		foreach (ParentChildTransactionItem item in enumerable)
		{
			((ConfigurableWhileLoop)item.TargetElement).SnapBuiltInsToSides();
		}
	}

	private static void HandleBuiltInMethodLockingAndMovement(List<TransactionItem> transactions)
	{
		List<BoundsChange<BuiltInConfigurableMethodCall>> list = transactions.BoundsChanges<BuiltInConfigurableMethodCall>().ToList();
		foreach (BoundsChange<BuiltInConfigurableMethodCall> item in list)
		{
			((ConfigurableWhileLoop)item.TargetElement.StructureBuiltInHelper.Structure).SnapSidesToBuiltIns();
			((ConfigurableWhileLoop)item.TargetElement.StructureBuiltInHelper.Structure).SlaveSequenceTerminalsToBuiltIns();
		}
		List<BoundsChange<ConfigurableWhileLoop>> list2 = transactions.BoundsChanges<ConfigurableWhileLoop>().ToList();
		foreach (BoundsChange<ConfigurableWhileLoop> item2 in list2)
		{
			item2.TargetElement.SnapBuiltInsToSides();
			item2.TargetElement.SlaveSequenceTerminalsToBuiltIns();
		}
		List<BoundsChange<NodeTerminal>> list3 = (from t in transactions.BoundsChanges<NodeTerminal>()
			where t.TargetElement.Node is ConfigurableWhileLoop && t.TargetElement.DataType == X3SequenceWireDataType.DataType
			select t).ToList();
		foreach (BoundsChange<NodeTerminal> item3 in list3)
		{
			((ConfigurableWhileLoop)item3.TargetElement.Node).SlaveSequenceTerminalsToBuiltIns();
		}
	}
}
