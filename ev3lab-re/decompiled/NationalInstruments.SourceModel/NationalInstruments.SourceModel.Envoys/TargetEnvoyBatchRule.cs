using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Envoys;

public class TargetEnvoyBatchRule : ModelBatchRule
{
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public override TransactionResultStatus Execute(List<TransactionItem> transactions, TransactionContext context)
	{
		List<TransactionResultStatus> list = new List<TransactionResultStatus>();
		list.Add(HandleNameChange(transactions, context));
		return context.TransactionHelper.GetEffectiveResult(list);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "context", Justification = "TODO")]
	private TransactionResultStatus HandleNameChange(List<TransactionItem> transactions, TransactionContext context)
	{
		IEnumerable<PropertyTransactionItem> enumerable = from t in transactions.OfType<PropertyTransactionItem>()
			where t.TargetElement is TargetEnvoy && t.PropertyName == "Name"
			select t;
		foreach (PropertyTransactionItem item in enumerable)
		{
			TargetEnvoy targetEnvoy = (TargetEnvoy)item.TargetElement;
			if (targetEnvoy.Definition != null)
			{
				targetEnvoy.Definition.Name = targetEnvoy.Name;
				if (targetEnvoy.Definition.Parent is Namespace obj)
				{
					obj.Name = targetEnvoy.Name;
				}
			}
		}
		return TransactionResultStatus.Success;
	}
}
