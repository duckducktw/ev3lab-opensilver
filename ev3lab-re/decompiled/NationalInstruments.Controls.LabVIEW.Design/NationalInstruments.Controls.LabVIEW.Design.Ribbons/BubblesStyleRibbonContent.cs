using System.Windows;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportProvideStyleRibbonContent(typeof(XamlElement), typeof(Bubbles))]
public class BubblesStyleRibbonContent : IProvideStyleRibbonContent
{
	private static StyleInfoBrushEntry[] _colorProperties = new StyleInfoBrushEntry[3]
	{
		new StyleInfoBrushEntry(new PropertyIdentifier("Background"), "Background"),
		new StyleInfoBrushEntry(new PropertyIdentifier("BorderBrush"), "Border"),
		new StyleInfoBrushEntry(new PropertyIdentifier("BubbleBrush"), "Bubble")
	};

	private static PropertyInfoAndModelValueEntry[] _valueProperties = new PropertyInfoAndModelValueEntry[4]
	{
		new PropertyInfoAndModelValueEntry(new PropertyIdentifier("Width"), "Width", typeof(double)),
		new PropertyInfoAndModelValueEntry(new PropertyIdentifier("Height"), "Height", typeof(double)),
		new PropertyInfoAndModelValueEntry(new PropertyIdentifier("BorderThickness"), "Border", typeof(Thickness)),
		new PropertyInfoAndModelValueEntry(new PropertyIdentifier("Opacity"), "Opacity", typeof(double))
	};

	private static XamlElementStyleInfo _styleInfo = new XamlElementStyleInfo(_colorProperties, showFontInfo: false, _valueProperties);

	public XamlElementStyleInfo StyleInfo => _styleInfo;
}
