using System;

namespace NationalInstruments.X3.ActivityEditor.Design.View;

public class OnSlideChangeChangedEventArgs : EventArgs
{
	public string Action { get; set; }

	public bool Canceled { get; set; }
}
