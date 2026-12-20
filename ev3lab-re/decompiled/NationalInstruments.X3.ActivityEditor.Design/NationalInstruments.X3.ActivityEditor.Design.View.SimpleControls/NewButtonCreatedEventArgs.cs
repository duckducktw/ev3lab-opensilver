using System;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

public class NewButtonCreatedEventArgs : EventArgs
{
	public RTBButtonType RTBButtonType { get; set; }

	public int FontSize { get; set; }

	public string Text { get; set; }

	public string Action { get; set; }

	public string ImageFileName { get; set; }

	public string ScrollOverImageFileName { get; set; }

	public bool Canceled { get; set; }
}
