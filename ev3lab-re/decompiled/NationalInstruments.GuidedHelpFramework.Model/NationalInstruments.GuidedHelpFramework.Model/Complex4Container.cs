using System.ComponentModel.Composition;

namespace NationalInstruments.GuidedHelpFramework.Model;

[Export(typeof(ITemplateContainer))]
public class Complex4Container : AbstractContainer
{
	public Complex4Container()
	{
		Name = "Complex 4";
		TemplateDataUniqueID = "Complex4";
		ButtonImagePathTag = "Complex4Container";
		ThumbnailTooltip = "16";
	}
}
