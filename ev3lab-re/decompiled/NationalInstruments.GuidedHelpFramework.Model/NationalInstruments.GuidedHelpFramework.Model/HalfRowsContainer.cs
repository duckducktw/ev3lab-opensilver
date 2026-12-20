using System.ComponentModel.Composition;

namespace NationalInstruments.GuidedHelpFramework.Model;

[Export(typeof(ITemplateContainer))]
public class HalfRowsContainer : AbstractContainer
{
	public HalfRowsContainer()
	{
		Name = "Half Rows";
		TemplateDataUniqueID = "HalfRows";
		ButtonImagePathTag = "HalfRowsContainer";
		ThumbnailTooltip = "6";
	}
}
