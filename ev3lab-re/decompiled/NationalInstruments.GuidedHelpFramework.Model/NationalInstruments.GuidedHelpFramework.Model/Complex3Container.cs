using System.ComponentModel.Composition;

namespace NationalInstruments.GuidedHelpFramework.Model;

[Export(typeof(ITemplateContainer))]
public class Complex3Container : AbstractContainer
{
	public Complex3Container()
	{
		Name = "Complex 3";
		TemplateDataUniqueID = "Complex3";
		ButtonImagePathTag = "Complex3Container";
		ThumbnailTooltip = "15";
	}
}
