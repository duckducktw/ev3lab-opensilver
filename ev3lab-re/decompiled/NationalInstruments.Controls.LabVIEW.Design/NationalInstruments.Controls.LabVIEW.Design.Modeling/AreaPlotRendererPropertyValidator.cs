using System.Linq;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportPropertyValidator("AreaPlotRenderer", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class AreaPlotRendererPropertyValidator : IPropertyValidator
{
	public void ValidateProperties(TypelessXamlElement elementToValidate)
	{
		NameWithNamespace nameWithNamespace = elementToValidate.AttributePropertyValues.Keys.FirstOrDefault((NameWithNamespace k) => k.Name == "FillTo");
		if (nameWithNamespace != null)
		{
			switch (elementToValidate.AttributePropertyValues[nameWithNamespace] as string)
			{
			case "FillToNegativeInfinity":
				elementToValidate.AttributePropertyValues[nameWithNamespace] = "NegativeInfinity";
				break;
			case "FillToPositiveInfinity":
				elementToValidate.AttributePropertyValues[nameWithNamespace] = "PositiveInfinity";
				break;
			case "FillToZero":
				elementToValidate.AttributePropertyValues[nameWithNamespace] = "Zero";
				break;
			}
			elementToValidate.RenameAttribute("FillTo", "FillBaseline");
		}
	}
}
