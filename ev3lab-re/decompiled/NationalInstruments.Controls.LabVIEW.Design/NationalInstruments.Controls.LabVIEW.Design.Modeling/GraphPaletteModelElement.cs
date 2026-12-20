using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportXamlElement("NationalInstruments.Controls.GraphInteractionPalette")]
public class GraphPaletteModelElement : FrontPanelModelElement, IPathHelper
{
	public new bool IsCandidatePath => true;

	public new bool ShowLabel => false;

	public override bool Reparentable => false;

	public override bool CanDelete => false;
}
