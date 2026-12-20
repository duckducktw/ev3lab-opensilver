using System.ComponentModel.Composition;

namespace NationalInstruments.GuidedHelpFramework.Model;

[Export(typeof(ITemplateContainer))]
public class FullContainer : AbstractContainer
{
	public FullContainer()
	{
		Name = "Full";
		TemplateDataUniqueID = "Full";
		ButtonImagePathTag = "FullContainer";
		ThumbnailTooltip = "1";
	}
}
