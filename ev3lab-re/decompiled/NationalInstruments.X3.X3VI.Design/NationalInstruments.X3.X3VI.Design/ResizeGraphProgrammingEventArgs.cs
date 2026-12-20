using System;

namespace NationalInstruments.X3.X3VI.Design;

public class ResizeGraphProgrammingEventArgs : EventArgs
{
	public int Height { get; set; }

	public ResizeGraphProgrammingEventArgs(int height)
	{
		Height = height;
	}
}
