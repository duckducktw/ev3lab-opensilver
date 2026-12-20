using NationalInstruments.LabVIEW.Design;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportXamlElement("NationalInstruments.Controls.LVImage")]
public class ImageModelElement : FrontPanelModelElement, IDropObject, ISuppressTabStopRibbonContent
{
	bool IDropObject.IsDropObject => true;

	public override bool DropDefaultTerminal => false;

	public bool HideTabStop => true;
}
