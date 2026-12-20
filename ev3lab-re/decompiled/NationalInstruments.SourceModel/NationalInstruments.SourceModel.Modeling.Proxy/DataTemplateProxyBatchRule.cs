using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.Composition;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

[ExportMetadata("ModelName", "VirtualInstrument")]
[PartCreationPolicy(CreationPolicy.NonShared)]
[Export(typeof(ModelBatchRule))]
public class DataTemplateProxyBatchRule : ModelBatchRule
{
	private List<DataTemplateProxy> _regenerateList = new List<DataTemplateProxy>();

	private ITransactionManager _regenerateTransactionManager;

	[Import]
	public ICompositionHost Host { get; set; }

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public override TransactionResultStatus Execute(List<TransactionItem> transactions, TransactionContext context)
	{
		List<DataTemplateProxy> list = new List<DataTemplateProxy>();
		IEnumerable<PropertyExpressionTransactionItem> enumerable = from t in transactions.OfType<PropertyExpressionTransactionItem>()
			where t.TargetElement is XamlElement
			select t;
		foreach (PropertyExpressionTransactionItem item in enumerable)
		{
			DataTemplateProxy dataTemplateProxy = null;
			XamlElement targetXamlElement = item.TargetXamlElement;
			dataTemplateProxy = FindOwningDataTemplate(targetXamlElement);
			if (dataTemplateProxy != null && dataTemplateProxy.TransactionManager != null)
			{
				list.Add(dataTemplateProxy);
			}
		}
		IEnumerable<DataTemplateProxy> enumerable2 = list.Distinct();
		foreach (DataTemplateProxy item2 in enumerable2)
		{
			if (_regenerateList.Count == 0)
			{
				_regenerateTransactionManager = item2.TransactionManager;
				_regenerateTransactionManager.OutermostTransactionEnding += TransactionManager_OutermostTransactionEnding;
			}
			_regenerateList.Add(item2);
		}
		return TransactionResultStatus.Success;
	}

	private void TransactionManager_OutermostTransactionEnding(object sender, TransactionEventArgs e)
	{
		_regenerateList.ForEach((DataTemplateProxy proxy) =>
		{
			proxy.Regenerate(doTransactions: true);
		});
		_regenerateList.Clear();
		_regenerateTransactionManager.OutermostTransactionEnding -= TransactionManager_OutermostTransactionEnding;
	}

	private static DataTemplateProxy FindOwningDataTemplate(XamlElement xamlElement)
	{
		XamlElement xamlElement2 = xamlElement;
		while (xamlElement2 != null)
		{
			XamlElement xamlElement3 = xamlElement2.Parent as XamlElement;
			if (xamlElement3 == null)
			{
				xamlElement3 = xamlElement2.OwningXamlElement;
			}
			if (xamlElement3 is DataTemplateProxy result)
			{
				return result;
			}
			xamlElement2 = xamlElement3;
		}
		return null;
	}
}
