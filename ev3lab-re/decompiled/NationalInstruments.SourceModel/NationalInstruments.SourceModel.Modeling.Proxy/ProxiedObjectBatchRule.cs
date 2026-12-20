using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Proxied", Justification = "TODO")]
public class ProxiedObjectBatchRule : ModelBatchRule
{
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public override TransactionResultStatus Execute(List<TransactionItem> transactions, TransactionContext context)
	{
		List<TransactionResultStatus> list = new List<TransactionResultStatus>();
		list.Add(HandleReparentingTransactions(transactions));
		return context.TransactionHelper.GetEffectiveResult(list);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private TransactionResultStatus HandleReparentingTransactions(List<TransactionItem> transactions)
	{
		IEnumerable<ParentChildTransactionItem> enumerable = from item in transactions.OfType<ParentChildTransactionItem>()
			where item.TargetElement is XamlElement
			select item;
		foreach (ParentChildTransactionItem item in enumerable)
		{
			XamlElement xamlElement = item.TargetElement as XamlElement;
			if (item.ChangeType != ParentChildChangeType.Insert || !(item.NewParent is XamlElement))
			{
				continue;
			}
			XamlElement xamlElement2 = item.NewParent as XamlElement;
			foreach (ProxiedElementEntry proxiedEntry in xamlElement2.ProxiedEntries)
			{
				xamlElement.GetProxiedEntryById(proxiedEntry.Id, createIfNotExists: true);
			}
		}
		return TransactionResultStatus.Success;
	}
}
