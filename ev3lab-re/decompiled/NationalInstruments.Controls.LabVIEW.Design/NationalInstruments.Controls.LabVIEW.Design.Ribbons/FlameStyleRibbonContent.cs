using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportProvideStyleRibbonContent(typeof(XamlElement), typeof(Flame))]
public class FlameStyleRibbonContent : IProvideStyleRibbonContent
{
	private static PropertyInfoAndModelValueEntry[] _valueProperties = new PropertyInfoAndModelValueEntry[3]
	{
		new PropertyInfoAndModelValueEntry(new PropertyIdentifier("Width"), "Width", typeof(double)),
		new PropertyInfoAndModelValueEntry(new PropertyIdentifier("Height"), "Height", typeof(double)),
		new PropertyInfoAndModelValueEntry(new PropertyIdentifier("Opacity"), "Opacity", typeof(double))
	};

	private static XamlElementStyleInfo _styleInfo = new XamlElementStyleInfo(new StyleInfoBrushEntry[0], showFontInfo: false, _valueProperties);

	public XamlElementStyleInfo StyleInfo => _styleInfo;
}
