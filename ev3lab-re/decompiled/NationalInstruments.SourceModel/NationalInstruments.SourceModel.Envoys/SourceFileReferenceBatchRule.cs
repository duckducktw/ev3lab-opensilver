using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Envoys;

public class SourceFileReferenceBatchRule : ModelBatchRule
{
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public override TransactionResultStatus Execute(List<TransactionItem> transactions, TransactionContext context)
	{
		List<TransactionResultStatus> list = new List<TransactionResultStatus>();
		list.Add(HandleStoragePath(transactions, context));
		return context.TransactionHelper.GetEffectiveResult(list);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "context", Justification = "TODO")]
	private TransactionResultStatus HandleStoragePath(List<TransactionItem> transactions, TransactionContext context)
	{
		IEnumerable<PropertyTransactionItem> enumerable = from t in transactions.OfType<PropertyTransactionItem>()
			where t.TargetElement is SourceFileReference && t.PropertyName == "FullStoragePath"
			select t;
		foreach (PropertyTransactionItem item in enumerable)
		{
			((SourceFileReference)item.TargetElement).FullStoragePathChanged((string)item.OldValue, (string)item.NewValue);
		}
		return TransactionResultStatus.Success;
	}
}
