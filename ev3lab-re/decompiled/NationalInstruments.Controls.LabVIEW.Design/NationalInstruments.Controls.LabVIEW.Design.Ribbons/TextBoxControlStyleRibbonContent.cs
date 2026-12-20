using System.Windows;
using System.Windows.Controls;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportProvideStyleRibbonContent(typeof(XamlElement), typeof(TextBox))]
public class TextBoxControlStyleRibbonContent : IProvideStyleRibbonContent, IRibbonContentInfoRestrictions
{
	private static StyleInfoBrushEntry[] _colorProperties = new StyleInfoBrushEntry[4]
	{
		new StyleInfoBrushEntry(new PropertyIdentifier("Foreground"), "Font"),
		new StyleInfoBrushEntry(new PropertyIdentifier("Background"), "Background"),
		new StyleInfoBrushEntry(new PropertyIdentifier("BorderBrush"), "Border"),
		new StyleInfoBrushEntry(new PropertyIdentifier("SelectionBrush"), "Selection Brush")
	};

	private static StyleInfoValueEntry[] _valueProperties = new StyleInfoValueEntry[7]
	{
		new StyleInfoValueEntry(new PropertyIdentifier("Width"), "Width", typeof(double)),
		new StyleInfoValueEntry(new PropertyIdentifier("Height"), "Height", typeof(double)),
		new StyleInfoValueEntry(new PropertyIdentifier("Opacity"), "Opacity", typeof(double)),
		new StyleInfoValueEntry(new PropertyIdentifier("TextAlignment"), "Text Alignment", typeof(TextAlignment)),
		new StyleInfoValueEntry(new PropertyIdentifier("TextWrapping"), "Text Wrapping", typeof(TextWrapping)),
		new StyleInfoValueEntry(new PropertyIdentifier("AcceptsReturn"), "Multiline", typeof(bool)),
		new StyleInfoValueEntry(new PropertyIdentifier("BorderThickness"), "Border", typeof(Thickness))
	};

	private static XamlElementStyleInfo _styleInfo = new XamlElementStyleInfo(_colorProperties, showFontInfo: true, _valueProperties);

	public XamlElementStyleInfo StyleInfo => _styleInfo;

	public AdornedTypeAcceptability CanAcceptAdornedType(FrameworkElement element)
	{
		if (!typeof(TextBox).IsAssignableFrom(((object)element).GetType()) && !typeof(StringControl).IsAssignableFrom(((object)element).GetType()))
		{
			return AdornedTypeAcceptability.Reject;
		}
		return AdornedTypeAcceptability.Accept;
	}
}
