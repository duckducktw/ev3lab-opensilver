using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportProvideStyleRibbonContent(typeof(GraphModelElement), typeof(Graph))]
public class GraphStyleRibbonContent : IProvideStyleRibbonContent
{
	private static StyleInfoBrushEntry[] _colorProperties = new StyleInfoBrushEntry[5]
	{
		new StyleInfoBrushEntry(new PropertyIdentifier("Foreground"), "Font"),
		new StyleInfoBrushEntry(new PropertyIdentifier("Background"), "Background"),
		new StyleInfoBrushEntry(new PropertyIdentifier("BorderBrush"), "Border"),
		new StyleInfoBrushEntry(new PropertyIdentifier("PlotAreaBackground"), "Plot Area"),
		new StyleInfoBrushEntry(new PropertyIdentifier("PlotAreaBorderBrush"), "Plot Area Border")
	};

	private static StyleInfoValueEntry[] _valueProperties = new StyleInfoValueEntry[3]
	{
		new StyleInfoValueEntry(new PropertyIdentifier("Width"), "Width", typeof(double)),
		new StyleInfoValueEntry(new PropertyIdentifier("Height"), "Height", typeof(double)),
		new StyleInfoValueEntry(new PropertyIdentifier("Opacity"), "Opacity", typeof(double))
	};

	private static XamlElementStyleInfo _styleInfo = new XamlElementStyleInfo(_colorProperties, showFontInfo: true, _valueProperties);

	public XamlElementStyleInfo StyleInfo => _styleInfo;
}
