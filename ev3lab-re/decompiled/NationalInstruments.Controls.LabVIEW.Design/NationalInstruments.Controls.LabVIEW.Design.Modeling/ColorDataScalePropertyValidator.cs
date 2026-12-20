using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportPropertyValidator("ColorDataScale", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class ColorDataScalePropertyValidator : IPropertyValidator
{
	private const string OldAdjusterPropertyName = "RangeAdjuster";

	private const string NewAdjusterPropertyName = "Adjuster";

	public void ValidateProperties(TypelessXamlElement elementToValidate)
	{
		elementToValidate.RenameAttribute("RangeAdjuster", "Adjuster");
	}
}
