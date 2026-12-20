using System;
using System.ComponentModel;

namespace NationalInstruments.X3.PluginInterfaces;

public interface IPluginChildWindowContent
{
	event EventHandler CloseWindow;

	event EventHandler<ShowCloseButtonEventArgs> ShowCloseButton;

	void OnClosing(CancelEventArgs e);
}
