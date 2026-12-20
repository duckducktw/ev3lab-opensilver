using System.ComponentModel.Composition;

namespace NationalInstruments.GuidedHelpFramework.Model;

[Export(typeof(ITemplateContainer))]
public class OneThirdTwoThirdWithRightSplitContainer : AbstractContainer
{
	public OneThirdTwoThirdWithRightSplitContainer()
	{
		Name = "One Third Two Third With Right Split";
		TemplateDataUniqueID = "OneThirdTwoThirdWithRightSplit";
		ButtonImagePathTag = "OneThirdTwoThirdWithRightSplitContainer";
		ThumbnailTooltip = "11";
	}
}
