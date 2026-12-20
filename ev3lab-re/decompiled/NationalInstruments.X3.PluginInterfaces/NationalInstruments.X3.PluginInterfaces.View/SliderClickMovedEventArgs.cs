using System;

namespace NationalInstruments.X3.PluginInterfaces.View;

public class SliderClickMovedEventArgs : EventArgs
{
	public double Value { get; set; }

	public SliderClickMovedEventArgs()
	{
	}

	public SliderClickMovedEventArgs(double value)
	{
		Value = value;
	}
}
