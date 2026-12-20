using System.Windows;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportProvideShowHideRibbonContent(typeof(XamlElement), typeof(Speedometer))]
public class SpeedometerShowHideRibbonContent : IProvideShowHideRibbonContent
{
	private static PropertyInfoAndModelValueEntry[] _showHideEntries = new PropertyInfoAndModelValueEntry[1]
	{
		new PropertyInfoAndModelValueEntry(new PropertyIdentifier("WarningArcVisibility"), "Warning Arc", typeof(Visibility))
	};

	private static ShowHideInfo _showHideInfo = new ShowHideInfo(_showHideEntries, showLabelCheck: true);

	public ShowHideInfo ShowHideInfo => _showHideInfo;
}
