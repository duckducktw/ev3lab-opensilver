using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class MethodCallTargetRule : InstanceRule
{
	private MethodCall Model => RegisteringElement as MethodCall;

	private IQualifiedObject TargetQualifiedObject => TargetElement as IQualifiedObject;

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public override TransactionResultStatus Execute(List<TransactionItem> transactions, TransactionContext context)
	{
		IEnumerable<PropertyTransactionItem> source = from x in transactions.OfType<PropertyTransactionItem>()
			where (x.PropertyName == "Width" || x.PropertyName == "Height") && CheckForTargetMatch(x)
			select x;
		if (source.Any())
		{
			Model.LayoutMethodCall(MethodCallSignatureChangeReason.Relink);
		}
		List<TransactionResultStatus> list = new List<TransactionResultStatus>();
		foreach (TransactionItem transaction in transactions)
		{
			list.Add(Execute(transaction, context));
		}
		return context.TransactionHelper.GetEffectiveResult(list);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "context", Justification = "TODO")]
	public TransactionResultStatus Execute(TransactionItem transaction, TransactionContext context)
	{
		PropertyTransactionItem propertyTransactionItem = transaction as PropertyTransactionItem;
		TransactionResultStatus result = TransactionResultStatus.Success;
		if (propertyTransactionItem != null && propertyTransactionItem.PropertyName == "Signature")
		{
			Model.LayoutMethodCall(MethodCallSignatureChangeReason.Relink);
		}
		return result;
	}

	private bool CheckForTargetMatch(TransactionItem t)
	{
		if (TargetElement is VirtualInstrument virtualInstrument)
		{
			return t.TargetElement == virtualInstrument.Icon.IconCanvasProxy;
		}
		return false;
	}
}
