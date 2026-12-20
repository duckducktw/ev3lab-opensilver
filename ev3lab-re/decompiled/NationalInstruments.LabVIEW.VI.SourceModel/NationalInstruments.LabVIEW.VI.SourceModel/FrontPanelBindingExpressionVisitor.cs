using System.Collections.Generic;
using System.Linq;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public static class FrontPanelBindingExpressionVisitor
{
	public static void VisitXamlElement(XamlElement xamlElement)
	{
		KeyValuePair<PropertyIdentifier, PropertyExpression>[] array = xamlElement.SetProperties.Where((KeyValuePair<PropertyIdentifier, PropertyExpression> pair) => pair.Value is BindingExpression).ToArray();
		VirtualInstrument virtualInstrument = VirtualInstrument.GetVirtualInstrument(xamlElement);
		if (virtualInstrument != null)
		{
			KeyValuePair<PropertyIdentifier, PropertyExpression>[] array2 = array;
			for (int num = 0; num < array2.Length; num++)
			{
				KeyValuePair<PropertyIdentifier, PropertyExpression> keyValuePair = array2[num];
				BindingExpression bindingExpression = keyValuePair.Value as BindingExpression;
				if (!(xamlElement.Parent is DataTemplateProxy) && string.IsNullOrEmpty(bindingExpression.ElementName))
				{
					DataItem dataItem = virtualInstrument.GetDataItem(bindingExpression.Path);
					virtualInstrument.BindingManager.SetBinding(xamlElement, keyValuePair.Key, dataItem);
				}
			}
		}
		foreach (XamlElement xamlElementDescendant in xamlElement.GetXamlElementDescendants())
		{
			VisitXamlElement(xamlElementDescendant);
		}
	}
}
