using System.ComponentModel.Composition;

namespace NationalInstruments.GuidedHelpFramework.Model;

[Export(typeof(ITemplateContainer))]
public class SmallBigSmallRowsWithSplitMiddleContainer : AbstractContainer
{
	public SmallBigSmallRowsWithSplitMiddleContainer()
	{
		Name = "Small Big Small Rows With Split Middle";
		TemplateDataUniqueID = "SmallBigSmallRowsWithSplitMiddle";
		ButtonImagePathTag = "SmallBigSmallRowsWithSplitMiddleContainer";
		ThumbnailTooltip = "9";
	}
}
