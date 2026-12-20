using System;
using System.IO;

namespace NationalInstruments.X3.PluginInterfaces;

public interface IX3SaveFileDialog
{
	string DefaultFileName { get; set; }

	string Filter { get; set; }

	string FileName { get; }

	string InitialDirectory { get; set; }

	void ShowDialog(Action<bool> showDialogFinished);

	Stream OpenFile();
}
