using System.Windows;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportProvideStyleRibbonContent(typeof(XamlElement), typeof(SquareLED))]
public class SquareLEDRibbonContent : IProvideStyleRibbonContent, IRibbonContentInfoRestrictions
{
	private static StyleInfoBrushEntry[] _colorProperties = new StyleInfoBrushEntry[5]
	{
		new StyleInfoBrushEntry(new PropertyIdentifier("Foreground"), "Font"),
		new StyleInfoBrushEntry(new PropertyIdentifier("Background"), "Background"),
		new StyleInfoBrushEntry(new PropertyIdentifier("BorderBrush"), "Border"),
		new StyleInfoBrushEntry(new PropertyIdentifier("TrueBrush"), "True"),
		new StyleInfoBrushEntry(new PropertyIdentifier("FalseBrush"), "False")
	};

	private static PropertyInfoAndModelValueEntry[] _valueProperties = new PropertyInfoAndModelValueEntry[3]
	{
		new PropertyInfoAndModelValueEntry(new PropertyIdentifier("Width"), "Width", typeof(double)),
		new PropertyInfoAndModelValueEntry(new PropertyIdentifier("Height"), "Height", typeof(double)),
		new PropertyInfoAndModelValueEntry(new PropertyIdentifier("Opacity"), "Opacity", typeof(double))
	};

	private static XamlElementStyleInfo _styleInfo = new XamlElementStyleInfo(_colorProperties, showFontInfo: true, _valueProperties);

	public XamlElementStyleInfo StyleInfo => _styleInfo;

	public AdornedTypeAcceptability CanAcceptAdornedType(FrameworkElement element)
	{
		if ((object)((object)element).GetType() != typeof(SquareLED))
		{
			return AdornedTypeAcceptability.Reject;
		}
		return AdornedTypeAcceptability.Accept;
	}
}
