using System.ComponentModel.Composition;

namespace NationalInstruments.GuidedHelpFramework.Model;

[Export(typeof(ITemplateContainer))]
public class HalfWithRightSplitContainer : AbstractContainer
{
	public HalfWithRightSplitContainer()
	{
		Name = "Half With Right Split";
		TemplateDataUniqueID = "HalfWithRightSplit";
		ButtonImagePathTag = "HalfWithRightSplitContainer";
		ThumbnailTooltip = "10";
	}
}
