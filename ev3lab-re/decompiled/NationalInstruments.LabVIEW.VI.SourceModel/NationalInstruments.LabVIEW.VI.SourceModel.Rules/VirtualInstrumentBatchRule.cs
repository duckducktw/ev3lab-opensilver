using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.SourceModel.Rules;

public class VirtualInstrumentBatchRule : ModelBatchRule
{
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public override TransactionResultStatus Execute(List<TransactionItem> transactions, TransactionContext context)
	{
		List<TransactionResultStatus> list = new List<TransactionResultStatus>();
		list.Add(HandleParenting(transactions, context));
		list.Add(HandleIcon(transactions, context));
		return context.TransactionHelper.GetEffectiveResult(list);
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private TransactionResultStatus HandleIcon(List<TransactionItem> transactions, TransactionContext context)
	{
		if (transactions.Any((TransactionItem t) => t is PropertyTransactionItem && t.TargetElement is Icon && (t as PropertyTransactionItem).PropertyName == "IsDefault"))
		{
			return TransactionResultStatus.Success;
		}
		foreach (TransactionItem item in transactions.Where((TransactionItem t) => context.ParentTransaction.GetTag("SemanticAnalysisTransaction") == null))
		{
			Icon iconFromIconChange = GetIconFromIconChange(item);
			if (iconFromIconChange != null)
			{
				iconFromIconChange.IsDefault = false;
				iconFromIconChange.EnsureView();
				iconFromIconChange.RuntimeXaml = string.Empty;
			}
		}
		return TransactionResultStatus.Success;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private Icon GetIconFromIconChange(TransactionItem item)
	{
		if (item is ParentChildTransactionItem { ChangeType: ParentChildChangeType.Remove } parentChildTransactionItem)
		{
			return parentChildTransactionItem.OldParent.GetFirstSelfAndAncestorOfType<Icon>();
		}
		return ((Element)item.TargetElement).GetFirstAncestorOfType<Icon>();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "context", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private TransactionResultStatus HandleParenting(List<TransactionItem> transactions, TransactionContext context)
	{
		IEnumerable<ParentChildTransactionItem> enumerable = from t in transactions.OfType<ParentChildTransactionItem>()
			where t.TargetElement is VirtualInstrument
			select t;
		foreach (ParentChildTransactionItem item in enumerable)
		{
			if (item.ChangeType == ParentChildChangeType.Insert)
			{
				VirtualInstrument virtualInstrument = item.TargetElement as VirtualInstrument;
				virtualInstrument.UpdateSignature();
				virtualInstrument.RuleRegistrar.RegisterTouchRule(typeof(VirtualInstrumentTouchRule), virtualInstrument);
				return TransactionResultStatus.Success;
			}
		}
		foreach (ParentChildTransactionItem item2 in transactions.OfType<ParentChildTransactionItem>())
		{
			if (item2.ChangeType == ParentChildChangeType.Insert)
			{
				VirtualInstrument.GetVirtualInstrument(item2.TargetElement as Element);
				if (item2.TargetElement is XamlElement && ((Element)item2.TargetElement).GetFirstAncestorOfType<BlockDiagram>() != null)
				{
					return TransactionResultStatus.FatalError;
				}
			}
		}
		return TransactionResultStatus.Success;
	}
}
