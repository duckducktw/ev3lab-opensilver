using System.ComponentModel.Composition;

namespace NationalInstruments.GuidedHelpFramework.Model;

[Export(typeof(ITemplateContainer))]
public class BigSmallRowsContainer : AbstractContainer
{
	public BigSmallRowsContainer()
	{
		Name = "Big Small Rows";
		TemplateDataUniqueID = "BigSmallRows";
		ButtonImagePathTag = "BigSmallRowsContainer";
		ThumbnailTooltip = "7";
	}
}
