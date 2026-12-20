using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel.Rules;

[PartCreationPolicy(CreationPolicy.NonShared)]
[ExportMetadata("ModelName", "VirtualInstrument")]
[Export(typeof(ModelBatchRule))]
public class ConfigurableFlatCaseStructureRule : ModelBatchRule
{
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public override TransactionResultStatus Execute(List<TransactionItem> transactions, TransactionContext context)
	{
		List<TransactionResultStatus> list = new List<TransactionResultStatus>();
		list.Add(HandleParenting(transactions, context));
		HandleInitialPositioning(transactions, context);
		HandleTunnels(transactions);
		HandleBoundsChanges(transactions);
		return context.TransactionHelper.GetEffectiveResult(list);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "context", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private TransactionResultStatus HandleParenting(List<TransactionItem> transactions, TransactionContext context)
	{
		IEnumerable<ParentChildTransactionItem> enumerable = from t in transactions.OfType<ParentChildTransactionItem>()
			where t.TargetElement is ConfigurableFlatCaseStructure && t.ChangeType == ParentChildChangeType.Insert
			select t;
		foreach (ParentChildTransactionItem item in enumerable)
		{
			ConfigurableFlatCaseStructure configurableFlatCaseStructure = (ConfigurableFlatCaseStructure)item.TargetElement;
			configurableFlatCaseStructure.EnsureView();
		}
		IEnumerable<ParentChildTransactionItem> enumerable2 = from t in transactions.OfType<ParentChildTransactionItem>()
			where t.TargetElement is CaseDiagram && t.AnyParent is ConfigurableFlatCaseStructure && t.ParentTransaction.GetTag("ParseTransaction") == null
			select t;
		foreach (ParentChildTransactionItem item2 in enumerable2)
		{
			CaseDiagram caseDiagram = item2.TargetElement as CaseDiagram;
			ConfigurableFlatCaseStructure configurableFlatCaseStructure2 = caseDiagram.Structure as ConfigurableFlatCaseStructure;
			if (item2.ChangeType == ParentChildChangeType.Insert)
			{
				configurableFlatCaseStructure2?.EnsureView();
			}
			else if (item2.ChangeType == ParentChildChangeType.Remove)
			{
				configurableFlatCaseStructure2 = item2.OldParent as ConfigurableFlatCaseStructure;
				configurableFlatCaseStructure2.EnsureView();
			}
		}
		return TransactionResultStatus.Success;
	}

	private static void HandleTunnels(List<TransactionItem> transactions)
	{
		IEnumerable<ParentChildTransactionItem> items = from t in transactions.OfType<ParentChildTransactionItem>()
			where t.TargetElement is ConfigurableCaseTunnel && t.ChangeType == ParentChildChangeType.Insert && t.NewParent is ConfigurableFlatCaseStructure
			select t;
		items.ForEach((ParentChildTransactionItem t) =>
		{
			((ConfigurableCaseTunnel)t.TargetElement).Delete();
		});
	}

	private static void HandleInitialPositioning(List<TransactionItem> transactions, TransactionContext context)
	{
		IEnumerable<ParentChildTransactionItem> enumerable = from t in transactions.OfType<ParentChildTransactionItem>()
			where t.TargetElement is ConfigurableFlatCaseStructure && t.ChangeType == ParentChildChangeType.Insert && context.ParentTransaction.GetTag("ParseTransaction") == null && context.ParentTransaction.GetTag("SwitchingCaseType") == null
			select t;
		foreach (ParentChildTransactionItem item in enumerable)
		{
			((ConfigurableFlatCaseStructure)item.TargetElement).SnapSequenceNodesToCenter();
			((ConfigurableFlatCaseStructure)item.TargetElement).KeepSequenceTerminalsInLine();
		}
		IEnumerable<ParentChildTransactionItem> enumerable2 = from t in transactions.OfType<ParentChildTransactionItem>()
			where t.TargetElement is ConfigurableCaseDiagram && t.ChangeType == ParentChildChangeType.Insert && context.ParentTransaction.GetTag("ParseTransaction") == null && t.NewParent is ConfigurableFlatCaseStructure && context.ParentTransaction.GetTag("SwitchingCaseType") == null
			select t;
		foreach (ParentChildTransactionItem item2 in enumerable2)
		{
			((ConfigurableCaseDiagram)item2.TargetElement).SnapSequenceNodesToCenter();
		}
	}

	private static void HandleBoundsChanges(List<TransactionItem> transactions)
	{
		List<BoundsChange<ConfigurableCaseDiagram>> list = transactions.BoundsChanges<ConfigurableCaseDiagram>().ToList();
		foreach (BoundsChange<ConfigurableCaseDiagram> item in list)
		{
			if (item.TargetElement.Structure is ConfigurableFlatCaseStructure)
			{
				((ConfigurableFlatCaseStructure)item.TargetElement.Structure).KeepSequenceTerminalsInLine();
			}
		}
	}
}
