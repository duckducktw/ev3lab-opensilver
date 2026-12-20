using System;
using System.Windows.Media;

namespace NationalInstruments.ShellControls;

public class BrushEventArgs : EventArgs
{
	private Brush _brush;

	public Brush Brush => _brush;

	public BrushEventArgs(Brush brush)
	{
		_brush = brush;
	}
}
