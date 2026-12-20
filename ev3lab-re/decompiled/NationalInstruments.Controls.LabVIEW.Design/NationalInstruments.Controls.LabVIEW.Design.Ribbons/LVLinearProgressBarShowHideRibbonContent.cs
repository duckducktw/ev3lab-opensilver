using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportProvideShowHideRibbonContent(typeof(XamlElement), typeof(LVLinearProgressBar))]
public class LVLinearProgressBarShowHideRibbonContent : IProvideShowHideRibbonContent
{
	private static PropertyInfoAndModelValueEntry[] _valueProperties = new PropertyInfoAndModelValueEntry[1]
	{
		new PropertyInfoAndModelValueEntry(new PropertyIdentifier("IsPercentVisible"), "Percentage", typeof(bool))
	};

	private static ShowHideInfo _showHideInfo = new ShowHideInfo(_valueProperties, showLabelCheck: true);

	public ShowHideInfo ShowHideInfo => _showHideInfo;
}
