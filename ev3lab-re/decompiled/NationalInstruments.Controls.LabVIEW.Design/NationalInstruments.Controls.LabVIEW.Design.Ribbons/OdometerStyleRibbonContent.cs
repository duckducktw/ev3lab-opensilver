using System.Windows;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportProvideStyleRibbonContent(typeof(XamlElement), typeof(Odometer))]
public class OdometerStyleRibbonContent : IProvideStyleRibbonContent
{
	private static StyleInfoBrushEntry[] _colorProperties = new StyleInfoBrushEntry[5]
	{
		new StyleInfoBrushEntry(new PropertyIdentifier("Foreground"), "Font"),
		new StyleInfoBrushEntry(new PropertyIdentifier("Background"), "Background"),
		new StyleInfoBrushEntry(new PropertyIdentifier("BorderBrush"), "Border"),
		new StyleInfoBrushEntry(new PropertyIdentifier("FractionForeground"), "Fraction Font"),
		new StyleInfoBrushEntry(new PropertyIdentifier("FractionBackground"), "Fraction Background")
	};

	private static StyleInfoValueEntry[] _valueProperties = new StyleInfoValueEntry[3]
	{
		new StyleInfoValueEntry(new PropertyIdentifier("Width"), "Width", typeof(double)),
		new StyleInfoValueEntry(new PropertyIdentifier("Height"), "Height", typeof(double)),
		new StyleInfoValueEntry(new PropertyIdentifier("BorderThickness"), "Border", typeof(Thickness))
	};

	private static XamlElementStyleInfo _styleInfo = new XamlElementStyleInfo(_colorProperties, showFontInfo: true, _valueProperties);

	public XamlElementStyleInfo StyleInfo => _styleInfo;
}
