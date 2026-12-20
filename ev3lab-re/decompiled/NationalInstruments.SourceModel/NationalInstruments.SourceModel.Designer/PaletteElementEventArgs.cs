using System;

namespace NationalInstruments.SourceModel.Designer;

public class PaletteElementEventArgs : EventArgs
{
	public DesignerPaletteBase Model { get; set; }

	public PaletteElement Element { get; set; }

	public PaletteElementEventArgs(DesignerPaletteBase model, PaletteElement element)
	{
		Model = model;
		Element = element;
	}
}
