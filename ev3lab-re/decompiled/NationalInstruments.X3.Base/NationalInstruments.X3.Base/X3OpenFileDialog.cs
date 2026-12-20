using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.PluginInterfaces;

namespace NationalInstruments.X3.Base;

public class X3OpenFileDialog : IX3OpenFileDialog
{
	private IClient _client;

	private List<string> _files;

	public string InitialDirectory { get; set; }

	public bool Multiselect { get; set; }

	public string Filter { get; set; }

	public FileInfo File
	{
		get
		{
			if (_files.Any())
			{
				return new FileInfo(_files.First());
			}
			return null;
		}
	}

	public IEnumerable<FileInfo> Files => _files.Select((string t) => new FileInfo(t));

	public X3OpenFileDialog(IClient client)
	{
		if (client == null)
		{
			throw new ArgumentNullException("client");
		}
		_client = client;
		_files = new List<string>();
		Filter = string.Empty;
		InitialDirectory = string.Empty;
	}

	public void ShowDialog(Action<bool> showDialogFinished)
	{
		_client.PromptForStorageName(new X3PromptForStorageNameOptions
		{
			InitialDirectory = InitialDirectory,
			Multiselect = Multiselect,
			Filter = Filter,
			PromptForOpen = true
		}, (IEnumerable<string> files) =>
		{
			_files = files.ToList();
			showDialogFinished(_files.Any());
		});
	}
}
