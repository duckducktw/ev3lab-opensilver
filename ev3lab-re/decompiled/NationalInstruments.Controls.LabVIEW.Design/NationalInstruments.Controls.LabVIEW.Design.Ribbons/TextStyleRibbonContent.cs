using System.Windows;
using System.Windows.Controls;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportProvideStyleRibbonContent(typeof(XamlElement), typeof(TextBlock))]
public class TextStyleRibbonContent : IProvideStyleRibbonContent
{
	private static StyleInfoBrushEntry[] _colorProperties = new StyleInfoBrushEntry[1]
	{
		new StyleInfoBrushEntry(new PropertyIdentifier("Foreground"), "Font")
	};

	private static StyleInfoValueEntry[] _valueProperties = new StyleInfoValueEntry[1]
	{
		new StyleInfoValueEntry(new PropertyIdentifier("TextAlignment"), "Text Alignment", typeof(TextAlignment))
	};

	private static XamlElementStyleInfo _styleInfo = new XamlElementStyleInfo(_colorProperties, showFontInfo: true, _valueProperties);

	public XamlElementStyleInfo StyleInfo => _styleInfo;
}
