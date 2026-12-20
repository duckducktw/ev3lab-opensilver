using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel.Rules;

public class DataAccessorBatchRule : ModelBatchRule
{
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public override TransactionResultStatus Execute(List<TransactionItem> transactions, TransactionContext context)
	{
		foreach (TransactionItem transaction2 in transactions)
		{
			if (transaction2 is PropertyTransactionItem transaction)
			{
				HandleProperty(transaction, context);
			}
			if (!(transaction2.TargetElement is DataItem))
			{
				continue;
			}
			DataItem dataItem = transaction2.TargetElement as DataItem;
			foreach (DataAccessor dataAccessor in dataItem.DataAccessors)
			{
				if (dataAccessor.State == ContentState.Attached)
				{
					dataAccessor.UpdateFromDataItem();
				}
			}
		}
		return TransactionResultStatus.Success;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "context", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private TransactionResultStatus HandleProperty(PropertyTransactionItem transaction, TransactionContext context)
	{
		if (transaction.PropertyName == "Bounds" && transaction.TargetElement is DataAccessor)
		{
			DataAccessor dataAccessor = transaction.TargetElement as DataAccessor;
			dataAccessor.UpdateTerminalGeometry();
		}
		return TransactionResultStatus.Success;
	}
}
