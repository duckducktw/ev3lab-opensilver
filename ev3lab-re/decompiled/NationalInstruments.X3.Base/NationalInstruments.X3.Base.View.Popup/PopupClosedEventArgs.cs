using System;

namespace NationalInstruments.X3.Base.View.Popup;

public class PopupClosedEventArgs : EventArgs
{
	public bool Cancel { get; private set; }

	public PopupClosedEventArgs(bool cancel)
	{
		Cancel = cancel;
	}
}
