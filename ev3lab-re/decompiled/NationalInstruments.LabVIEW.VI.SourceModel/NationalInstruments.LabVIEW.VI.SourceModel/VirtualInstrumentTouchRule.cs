using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class VirtualInstrumentTouchRule : TouchRule
{
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public override TransactionResultStatus Execute(List<TransactionItem> transactions, TransactionContext context)
	{
		VirtualInstrument virtualInstrument = TargetElement as VirtualInstrument;
		List<TransactionResultStatus> results = new List<TransactionResultStatus>();
		bool flag = false;
		IEnumerable<PropertyExpressionSetTransactionItem> enumerable = from t in transactions.OfType<PropertyExpressionSetTransactionItem>()
			where t.TargetElement is IconPanelModelElement
			select t;
		foreach (PropertyExpressionSetTransactionItem item in enumerable)
		{
			if ((item.TargetElement is IconPanelModelElement iconPanelModelElement && iconPanelModelElement == virtualInstrument.Icon.IconCanvasProxy && item.Property.FullName == "Width") || item.Property.FullName == "Height")
			{
				flag = true;
			}
		}
		IEnumerable<TransactionItem> source = transactions.Where((TransactionItem t) => t.TargetElement is DataItem);
		if (source.Any())
		{
			flag = true;
		}
		else
		{
			IEnumerable<TransactionItem> source2 = transactions.Where((TransactionItem t) => t.TargetElement is Namespace || (t.TargetElement is VirtualInstrument && t is TypedPropertyTransactionItem<QualifiedName>));
			if (source2.Any())
			{
				virtualInstrument.UpdateSignatureMethodName();
			}
		}
		if (flag)
		{
			virtualInstrument.UpdateSignature();
			if (virtualInstrument.Icon != null)
			{
				virtualInstrument.Icon.EnsureView();
			}
		}
		return context.TransactionHelper.GetEffectiveResult(results);
	}
}
