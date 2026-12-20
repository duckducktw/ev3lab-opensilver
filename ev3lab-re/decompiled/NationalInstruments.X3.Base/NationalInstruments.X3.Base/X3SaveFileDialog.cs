using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.PluginInterfaces;

namespace NationalInstruments.X3.Base;

public class X3SaveFileDialog : IX3SaveFileDialog
{
	private IClient _client;

	public string DefaultFileName { get; set; }

	public string Filter { get; set; }

	public string FileName { get; private set; }

	public string InitialDirectory { get; set; }

	public X3SaveFileDialog(IClient client)
	{
		if (client == null)
		{
			throw new ArgumentNullException("client");
		}
		_client = client;
		DefaultFileName = string.Empty;
		FileName = string.Empty;
		Filter = string.Empty;
		InitialDirectory = string.Empty;
	}

	public void ShowDialog(Action<bool> showDialogFinished)
	{
		_client.PromptForStorageName(new X3PromptForStorageNameOptions
		{
			InitialDirectory = InitialDirectory,
			DefaultFileName = DefaultFileName,
			Filter = Filter,
			PromptForOpen = false
		}, (IEnumerable<string> files) =>
		{
			FileName = files.FirstOrDefault();
			showDialogFinished(files.Any());
		});
	}

	public Stream OpenFile()
	{
		return new FileStream(FileName, FileMode.Create, FileAccess.ReadWrite);
	}
}
