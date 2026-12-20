using System;
using System.Windows.Documents;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

public class EditHyperlinkEventArgs : EventArgs
{
	public Hyperlink Hyperlink { get; set; }
}
