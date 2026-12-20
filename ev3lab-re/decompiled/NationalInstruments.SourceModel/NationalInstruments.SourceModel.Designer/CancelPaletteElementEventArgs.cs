using System.ComponentModel;

namespace NationalInstruments.SourceModel.Designer;

public class CancelPaletteElementEventArgs : CancelEventArgs
{
	public DesignerPaletteBase Model { get; set; }

	public PaletteElement Element { get; set; }

	public CancelPaletteElementEventArgs(DesignerPaletteBase model, PaletteElement element)
	{
		Model = model;
		Element = element;
	}
}
