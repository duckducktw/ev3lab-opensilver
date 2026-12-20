using System.ComponentModel.Composition;

namespace NationalInstruments.GuidedHelpFramework.Model;

[Export(typeof(ITemplateContainer))]
public class TwoThirdOneThirdWithRightSplitContainer : AbstractContainer
{
	public TwoThirdOneThirdWithRightSplitContainer()
	{
		Name = "Two Third One Third With Right Split";
		TemplateDataUniqueID = "TwoThirdOneThirdWithRightSplit";
		ButtonImagePathTag = "TwoThirdOneThirdWithRightSplitContainer";
		ThumbnailTooltip = "12";
	}
}
