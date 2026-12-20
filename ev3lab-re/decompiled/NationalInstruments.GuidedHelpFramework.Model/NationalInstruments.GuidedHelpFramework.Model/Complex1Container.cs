using System.ComponentModel.Composition;

namespace NationalInstruments.GuidedHelpFramework.Model;

[Export(typeof(ITemplateContainer))]
public class Complex1Container : AbstractContainer
{
	public Complex1Container()
	{
		Name = "Complex 1";
		TemplateDataUniqueID = "Complex1";
		ButtonImagePathTag = "Complex1Container";
		ThumbnailTooltip = "14";
	}
}
