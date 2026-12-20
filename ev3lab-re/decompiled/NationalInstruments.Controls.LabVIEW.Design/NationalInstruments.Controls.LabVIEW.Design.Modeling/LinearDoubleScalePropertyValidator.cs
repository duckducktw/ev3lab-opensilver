using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportPropertyValidator("LinearDoubleScale", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class LinearDoubleScalePropertyValidator : IPropertyValidator
{
	private const string OldAdjusterPropertyName = "Adjuster";

	private const string NewAdjusterPropertyName = "RangeAdjuster";

	public void ValidateProperties(TypelessXamlElement elementToValidate)
	{
		elementToValidate.RenameAttribute("Adjuster", "RangeAdjuster");
	}
}
