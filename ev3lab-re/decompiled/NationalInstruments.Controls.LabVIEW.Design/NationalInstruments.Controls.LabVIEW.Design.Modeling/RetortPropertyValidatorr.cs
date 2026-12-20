using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportPropertyValidator("Retort", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class RetortPropertyValidatorr : IPropertyValidator
{
	public void ValidateProperties(TypelessXamlElement elementToValidate)
	{
		elementToValidate.RenameAttribute("Depth", "FluidHeight");
	}
}
