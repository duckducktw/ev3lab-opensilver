using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportXamlElement("NationalInstruments.Controls.LVMediaViewer")]
public class LVMediaViewerModelElement : ControlModelElement
{
	public override bool DropDefaultTerminal => false;
}
