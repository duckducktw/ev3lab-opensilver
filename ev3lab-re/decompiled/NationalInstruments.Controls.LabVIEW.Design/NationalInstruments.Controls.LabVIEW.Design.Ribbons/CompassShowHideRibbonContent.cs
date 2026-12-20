using System.Windows;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportProvideShowHideRibbonContent(typeof(XamlElement), typeof(Compass))]
public sealed class CompassShowHideRibbonContent : IProvideShowHideRibbonContent
{
	private static PropertyInfoAndModelValueEntry[] _colorProperties = new PropertyInfoAndModelValueEntry[2]
	{
		new PropertyInfoAndModelValueEntry(new PropertyIdentifier("ReverseNeedleVisibility"), "Reverse Needle", typeof(Visibility)),
		new PropertyInfoAndModelValueEntry(new PropertyIdentifier("NumericHeadingVisibility"), "Numeric Heading Display", typeof(Visibility))
	};

	private static ShowHideInfo _styleInfo = new ShowHideInfo(_colorProperties, showLabelCheck: true);

	public ShowHideInfo ShowHideInfo => _styleInfo;
}
