using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace NationalInstruments.X3.PluginInterfaces;

public interface IX3OpenFileDialog
{
	string InitialDirectory { get; set; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multiselect", Justification = "No")]
	bool Multiselect { get; set; }

	string Filter { get; set; }

	FileInfo File { get; }

	IEnumerable<FileInfo> Files { get; }

	void ShowDialog(Action<bool> showDialogFinished);
}
