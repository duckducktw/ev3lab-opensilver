using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportProvideStyleRibbonContent(typeof(XamlElement), typeof(GlassPipeBend))]
public class GlassPipeBendStyleRibbonContent : IProvideStyleRibbonContent
{
	private static StyleInfoBrushEntry[] _colorProperties = new StyleInfoBrushEntry[1]
	{
		new StyleInfoBrushEntry(new PropertyIdentifier("Background"), "Liquid")
	};

	private static PropertyInfoAndModelValueEntry[] _valueProperties = new PropertyInfoAndModelValueEntry[3]
	{
		new PropertyInfoAndModelValueEntry(new PropertyIdentifier("Width"), "Width", typeof(double)),
		new PropertyInfoAndModelValueEntry(new PropertyIdentifier("Height"), "Height", typeof(double)),
		new PropertyInfoAndModelValueEntry(new PropertyIdentifier("Opacity"), "Opacity", typeof(double))
	};

	private static XamlElementStyleInfo _styleInfo = new XamlElementStyleInfo(_colorProperties, showFontInfo: false, _valueProperties);

	public XamlElementStyleInfo StyleInfo => _styleInfo;
}
