using System;
using System.Windows.Documents;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

public class EditButtonEventArgs : EventArgs
{
	public InlineUIContainer ButtonInlineUIContainer { get; set; }
}
