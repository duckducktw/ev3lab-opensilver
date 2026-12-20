using System.Collections.Generic;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

public static class ArrayViewerControlModelExtensions
{
	public static PropertyIdentifier PropertyBoundToValuePath(this XamlElement controlModel)
	{
		foreach (KeyValuePair<PropertyIdentifier, PropertyExpression> setProperty in controlModel.SetProperties)
		{
			if (setProperty.Value is BindingExpression { ElementName: null, Path: "Value" })
			{
				return setProperty.Key;
			}
		}
		return null;
	}
}
