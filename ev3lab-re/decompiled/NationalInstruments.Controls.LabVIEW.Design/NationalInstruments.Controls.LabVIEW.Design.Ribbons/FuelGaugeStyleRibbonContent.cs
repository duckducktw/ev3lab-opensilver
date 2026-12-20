using System.Windows;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportProvideStyleRibbonContent(typeof(XamlElement), typeof(FuelGauge))]
public class FuelGaugeStyleRibbonContent : IProvideStyleRibbonContent
{
	private static StyleInfoBrushEntry[] _colorProperties = new StyleInfoBrushEntry[5]
	{
		new StyleInfoBrushEntry(new PropertyIdentifier("Foreground"), "Font"),
		new StyleInfoBrushEntry(new PropertyIdentifier("BorderBrush"), "Border"),
		new StyleInfoBrushEntry(new PropertyIdentifier("PointerBrush"), "Pointer"),
		new StyleInfoBrushEntry(new PropertyIdentifier("WarningArcBrush"), "Warning Arc"),
		new StyleInfoBrushEntry(new PropertyIdentifier("LowFuelBrush"), "Low Fuel")
	};

	private static StyleInfoValueEntry[] _valueProperties = new StyleInfoValueEntry[4]
	{
		new StyleInfoValueEntry(new PropertyIdentifier("Width"), "Width", typeof(double)),
		new StyleInfoValueEntry(new PropertyIdentifier("Height"), "Height", typeof(double)),
		new StyleInfoValueEntry(new PropertyIdentifier("BorderThickness"), "Border", typeof(Thickness)),
		new StyleInfoValueEntry(new PropertyIdentifier("Opacity"), "Opacity", typeof(double))
	};

	private static XamlElementStyleInfo _styleInfo = new XamlElementStyleInfo(_colorProperties, showFontInfo: false, _valueProperties);

	public XamlElementStyleInfo StyleInfo => _styleInfo;
}
