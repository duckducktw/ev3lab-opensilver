using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportPropertyValidator("LVHyperlinkControl", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class HyperlinkPropertyValidator : IPropertyValidator
{
	public void ValidateProperties(TypelessXamlElement elementToValidate)
	{
		elementToValidate.RenameAttribute("DisplayText", "Content");
		elementToValidate.RenameAttribute("Target", "TargetUrl");
	}
}
