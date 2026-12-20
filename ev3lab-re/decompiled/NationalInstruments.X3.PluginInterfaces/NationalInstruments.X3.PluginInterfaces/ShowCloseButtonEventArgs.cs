using System;

namespace NationalInstruments.X3.PluginInterfaces;

public class ShowCloseButtonEventArgs : EventArgs
{
	public bool ShowCloseButton { get; set; }

	public ShowCloseButtonEventArgs(bool showCloseButton)
	{
		ShowCloseButton = showCloseButton;
	}
}
