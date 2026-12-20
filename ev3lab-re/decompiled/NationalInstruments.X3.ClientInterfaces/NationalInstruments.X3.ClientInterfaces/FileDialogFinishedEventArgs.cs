using System;
using System.Collections.Generic;

namespace NationalInstruments.X3.ClientInterfaces;

public class FileDialogFinishedEventArgs : EventArgs
{
	public IEnumerable<string> Files { get; set; }

	public bool Canceled { get; set; }
}
