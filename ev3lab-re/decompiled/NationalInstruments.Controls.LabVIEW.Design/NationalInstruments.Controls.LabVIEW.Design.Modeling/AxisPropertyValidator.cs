using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportPropertyValidator("Axis", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class AxisPropertyValidator : IPropertyValidator
{
	public void ValidateProperties(TypelessXamlElement elementToValidate)
	{
		foreach (NameWithNamespace key in elementToValidate.ElementPropertyValues.Keys)
		{
			TypelessXamlElement typelessXamlElement = elementToValidate.ElementPropertyValues[key] as TypelessXamlElement;
			if (typelessXamlElement != null && typelessXamlElement.ParsedType.Name == "ScaleDivisions")
			{
				typelessXamlElement.ParsedType.Name = "RangeLabeledDivisions";
				typelessXamlElement.ElementPropertyValues.RemoveKeysWhere((NameWithNamespace key) => key.Name == "ScaleDivisions.RenderTransform");
				typelessXamlElement.AttributePropertyValues.RemoveKeysWhere((NameWithNamespace key) => key.Name == "TickLength");
				typelessXamlElement.AttributePropertyValues.RemoveKeysWhere((NameWithNamespace key) => key.Name == "TickThickness");
			}
		}
	}
}
