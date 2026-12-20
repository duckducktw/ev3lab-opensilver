using System.Windows;
using System.Windows.Controls;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportProvideStyleRibbonContent(typeof(XamlElement), typeof(Control))]
public class NumericTextBoxStyleRibbonContent : IProvideStyleRibbonContent, IRibbonContentInfoRestrictions
{
	private static StyleInfoBrushEntry[] _colorProperties = new StyleInfoBrushEntry[3]
	{
		new StyleInfoBrushEntry(new PropertyIdentifier("Foreground"), "Font"),
		new StyleInfoBrushEntry(new PropertyIdentifier("Background"), "Background"),
		new StyleInfoBrushEntry(new PropertyIdentifier("BorderBrush"), "Border")
	};

	private static StyleInfoValueEntry[] _valueProperties = new StyleInfoValueEntry[6]
	{
		new StyleInfoValueEntry(new PropertyIdentifier("Width"), "Width", typeof(double)),
		new StyleInfoValueEntry(new PropertyIdentifier("Height"), "Height", typeof(double)),
		new StyleInfoValueEntry(new PropertyIdentifier("BorderThickness"), "Border", typeof(Thickness)),
		new StyleInfoValueEntry(new PropertyIdentifier("Opacity"), "Opacity", typeof(double)),
		new StyleInfoValueEntry(new PropertyIdentifier("TextAlignment"), "Text Alignment", typeof(TextAlignment)),
		new StyleInfoValueEntry(new PropertyIdentifier("ButtonsLocation"), "Button Side", typeof(HorizontalLocation))
	};

	private static XamlElementStyleInfo _styleInfo = new XamlElementStyleInfo(_colorProperties, showFontInfo: true, _valueProperties);

	public XamlElementStyleInfo StyleInfo => _styleInfo;

	public AdornedTypeAcceptability CanAcceptAdornedType(FrameworkElement element)
	{
		if (!NumericRibbonHelpers.TypeInheritsFromAnyGenericDefinition(((object)element).GetType(), typeof(NumericTextBox<>)) && !NumericRibbonHelpers.TypeInheritsFromAnyGenericDefinition(((object)element).GetType(), typeof(RadixNumericTextBox<>)))
		{
			return AdornedTypeAcceptability.Reject;
		}
		return AdornedTypeAcceptability.Accept;
	}
}
