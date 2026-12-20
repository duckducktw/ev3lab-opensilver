using System;

namespace NationalInstruments.X3.Model;

public interface IGoToPalette
{
	event EventHandler<GoToPaletteEventArgs> GoToPalette;
}
