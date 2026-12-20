using System;

namespace NationalInstruments.X3.Base.View;

public class PrintJobCompletedArgs : EventArgs
{
	public bool ShowError { get; set; }

	public PrintJobCompletedArgs(bool showError)
	{
		ShowError = showError;
	}
}
