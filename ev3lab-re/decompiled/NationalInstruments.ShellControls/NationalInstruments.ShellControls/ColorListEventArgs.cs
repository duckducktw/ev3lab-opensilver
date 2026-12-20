using System;
using System.Windows.Media;

namespace NationalInstruments.ShellControls;

public class ColorListEventArgs : EventArgs
{
	private Brush _color;

	public Brush Color => _color;

	public ColorListEventArgs(Brush color)
	{
		_color = color;
	}
}
