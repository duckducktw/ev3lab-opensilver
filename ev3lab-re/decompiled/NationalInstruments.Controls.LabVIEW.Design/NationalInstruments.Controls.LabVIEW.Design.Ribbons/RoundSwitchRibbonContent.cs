using System.Windows;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportProvideStyleRibbonContent(typeof(XamlElement), typeof(RoundSwitch))]
public class RoundSwitchRibbonContent : IProvideStyleRibbonContent, IRibbonContentInfoRestrictions
{
	private static StyleInfoBrushEntry[] _colorProperties = new StyleInfoBrushEntry[3]
	{
		new StyleInfoBrushEntry(new PropertyIdentifier("Foreground"), "Font"),
		new StyleInfoBrushEntry(new PropertyIdentifier("Background"), "Background"),
		new StyleInfoBrushEntry(new PropertyIdentifier("BorderBrush"), "Border")
	};

	private static StyleInfoValueEntry[] _valueProperties = new StyleInfoValueEntry[3]
	{
		new StyleInfoValueEntry(new PropertyIdentifier("Width"), "Width", typeof(double)),
		new StyleInfoValueEntry(new PropertyIdentifier("Height"), "Height", typeof(double)),
		new StyleInfoValueEntry(new PropertyIdentifier("Opacity"), "Opacity", typeof(double))
	};

	private static XamlElementStyleInfo _styleInfo = new XamlElementStyleInfo(_colorProperties, showFontInfo: true, _valueProperties);

	public XamlElementStyleInfo StyleInfo => _styleInfo;

	public AdornedTypeAcceptability CanAcceptAdornedType(FrameworkElement element)
	{
		if ((object)((object)element).GetType() != typeof(RoundSwitch))
		{
			return AdornedTypeAcceptability.Reject;
		}
		return AdornedTypeAcceptability.Accept;
	}
}
