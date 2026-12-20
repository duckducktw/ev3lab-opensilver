using System;

namespace NationalInstruments.X3.Model;

public class GoToPaletteEventArgs : EventArgs
{
	public string PaletteItemName { get; set; }

	public GoToPaletteEventArgs(string paletteItemName)
	{
		PaletteItemName = paletteItemName;
	}
}
