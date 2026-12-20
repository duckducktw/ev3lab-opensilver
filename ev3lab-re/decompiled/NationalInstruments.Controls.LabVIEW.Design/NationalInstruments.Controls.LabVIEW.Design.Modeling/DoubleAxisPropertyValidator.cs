using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportPropertyValidator("DoubleAxis", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class DoubleAxisPropertyValidator : IPropertyValidator
{
	public void ValidateProperties(TypelessXamlElement elementToValidate)
	{
		NameWithNamespace key = new NameWithNamespace("Adjuster", "http://schemas.ni.com/controls/2009/xaml/presentation");
		if (elementToValidate.AttributePropertyValues.TryGetValue(key, out var _) && (string)elementToValidate.AttributePropertyValues[key] == "ChartContinuously")
		{
			elementToValidate.AttributePropertyValues[key] = "ContinuousChart";
		}
	}
}
