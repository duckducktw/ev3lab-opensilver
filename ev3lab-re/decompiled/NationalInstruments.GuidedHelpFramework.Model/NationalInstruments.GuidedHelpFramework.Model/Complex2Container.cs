using System.ComponentModel.Composition;

namespace NationalInstruments.GuidedHelpFramework.Model;

[Export(typeof(ITemplateContainer))]
public class Complex2Container : AbstractContainer
{
	public Complex2Container()
	{
		Name = "Complex 2";
		TemplateDataUniqueID = "Complex2";
		ButtonImagePathTag = "Complex2Container";
		ThumbnailTooltip = "13";
	}
}
