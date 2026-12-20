using System.ComponentModel.Composition;

namespace NationalInstruments.GuidedHelpFramework.Model;

[Export(typeof(ITemplateContainer))]
public class SmallBigSmallRowsContainer : AbstractContainer
{
	public SmallBigSmallRowsContainer()
	{
		Name = "Small Big Small Rows";
		TemplateDataUniqueID = "SmallBigSmallRows";
		ButtonImagePathTag = "SmallBigSmallRowsContainer";
		ThumbnailTooltip = "8";
	}
}
