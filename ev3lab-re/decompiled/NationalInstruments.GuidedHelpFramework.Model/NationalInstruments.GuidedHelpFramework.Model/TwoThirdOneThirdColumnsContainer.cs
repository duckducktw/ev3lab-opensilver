using System.ComponentModel.Composition;

namespace NationalInstruments.GuidedHelpFramework.Model;

[Export(typeof(ITemplateContainer))]
public class TwoThirdOneThirdColumnsContainer : AbstractContainer
{
	public TwoThirdOneThirdColumnsContainer()
	{
		Name = "Two Third One Third Columns";
		TemplateDataUniqueID = "TwoThirdOneThirdColumns";
		ButtonImagePathTag = "TwoThirdOneThirdColumnsContainer";
		ThumbnailTooltip = "4";
	}
}
