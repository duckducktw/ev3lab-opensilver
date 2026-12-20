using NationalInstruments.SourceModel.Designer;

namespace NationalInstruments.LabVIEW.Design;

public class ControlCreationInfo
{
	public ICreateControls ControlCreator { get; set; }

	public PaletteElementLeaf PaletteElement { get; set; }

	public bool Indicator { get; set; }
}
