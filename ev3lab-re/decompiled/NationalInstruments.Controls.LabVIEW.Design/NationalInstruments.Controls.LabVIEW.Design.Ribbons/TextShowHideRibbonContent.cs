using System.Collections.Generic;
using System.Windows.Controls;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportProvideShowHideRibbonContent(typeof(XamlElement), typeof(TextBlock))]
public class TextShowHideRibbonContent : IProvideShowHideRibbonContent
{
	private static ShowHideInfo _showHideInfo = new ShowHideInfo(new List<PropertyInfoAndModelValueEntry>(), showLabelCheck: false);

	public ShowHideInfo ShowHideInfo => _showHideInfo;
}
