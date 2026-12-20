using System.Windows;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportProvideShowHideRibbonContent(typeof(ArrayViewerProxy), typeof(ArrayViewer))]
public class ArrayViewerShowHideRibbonContent : IProvideShowHideRibbonContent
{
	private static PropertyInfoAndModelValueEntry[] _showHideEntries = new PropertyInfoAndModelValueEntry[1]
	{
		new PropertyInfoAndModelValueEntry(new PropertyIdentifier("IndexVisibility"), "Index", typeof(Visibility))
	};

	private static ShowHideInfo _showHideInfo = new ShowHideInfo(_showHideEntries, showLabelCheck: true);

	public ShowHideInfo ShowHideInfo => _showHideInfo;
}
