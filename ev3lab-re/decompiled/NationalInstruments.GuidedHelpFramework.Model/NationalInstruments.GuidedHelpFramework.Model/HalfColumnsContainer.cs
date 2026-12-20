using System.ComponentModel.Composition;

namespace NationalInstruments.GuidedHelpFramework.Model;

[Export(typeof(ITemplateContainer))]
public class HalfColumnsContainer : AbstractContainer
{
	public HalfColumnsContainer()
	{
		Name = "Half Columns";
		TemplateDataUniqueID = "HalfColumns";
		ButtonImagePathTag = "HalfColumnsContainer";
		ThumbnailTooltip = "3";
	}
}
