using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportPropertyValidator("Beaker", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class BeakerPropertyValidatorr : IPropertyValidator
{
	public void ValidateProperties(TypelessXamlElement elementToValidate)
	{
		elementToValidate.RenameAttribute("Depth", "FluidHeight");
	}
}
