using System.ComponentModel.Composition;

namespace NationalInstruments.GuidedHelpFramework.Model;

[Export(typeof(ITemplateContainer))]
public class SmallBigRowsContainer : AbstractContainer
{
	public SmallBigRowsContainer()
	{
		Name = "Small Big Rows";
		TemplateDataUniqueID = "SmallBigRows";
		ButtonImagePathTag = "SmallBigRowsContainer";
		ThumbnailTooltip = "5";
	}
}
