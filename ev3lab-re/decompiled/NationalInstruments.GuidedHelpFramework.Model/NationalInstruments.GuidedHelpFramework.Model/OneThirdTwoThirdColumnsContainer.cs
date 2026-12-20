using System.ComponentModel.Composition;

namespace NationalInstruments.GuidedHelpFramework.Model;

[Export(typeof(ITemplateContainer))]
public class OneThirdTwoThirdColumnsContainer : AbstractContainer
{
	public OneThirdTwoThirdColumnsContainer()
	{
		Name = "One Third Two Third Columns";
		TemplateDataUniqueID = "OneThirdTwoThirdColumns";
		ButtonImagePathTag = "OneThirdTwoThirdColumnsContainer";
		ThumbnailTooltip = "2";
	}
}
