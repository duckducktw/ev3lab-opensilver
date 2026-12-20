using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.IO;
using System.Linq;
using System.Windows;
using NationalInstruments.SourceModel.Naming;
using NationalInstruments.X3.App;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.Model.Block;

[Export(typeof(IVILibService))]
public class VILibService : IVILibService, IPartImportsSatisfiedNotification
{
	private const string GenericString = "";

	private const string PBRString = "PBR";

	private const string NXTString = "NXT";

	private const string VILibPrefix = "vi.lib_";

	private const string VIsDirectory = "VIs";

	private Dictionary<string, Dictionary<string, string>> _targetToDictionary = new Dictionary<string, Dictionary<string, string>>();

	private static readonly string[] _viLibStrings = new string[3] { "", "PBR", "NXT" };

	[Import]
	public IClient Client { get; set; }

	public void OnImportsSatisfied()
	{
		if (!Application.Current.IsRunningOutOfBrowser && !OperatingSystem.IsBrowser())
		{
			return;
		}
		_ = DateTime.Now;
		string[] viLibStrings = _viLibStrings;
		foreach (string key in viLibStrings)
		{
			_targetToDictionary[key] = new Dictionary<string, string>();
		}
		string path = Client.AbsolutizePath(Pseudopaths.BlocksDirectory);
		List<string> list = Directory.EnumerateDirectories(path).ToList();
		list.DeleteWhere((string t) => Path.GetFileName(t) == "LEGO");
		string item = Client.AbsolutizePath(Pseudopaths.LEGOBlocksDirectory);
		list.Insert(0, item);
		foreach (string item2 in list)
		{
			string[] viLibStrings2 = _viLibStrings;
			foreach (string text in viLibStrings2)
			{
				string directory = Path.Combine(item2, "VIs", text);
				PutFilesIntoDictionary(directory, _targetToDictionary[text]);
			}
		}
		_ = DateTime.Now;
	}

	private void PutFilesIntoDictionary(string directory, Dictionary<string, string> nameToPathDictionary)
	{
		if (!Directory.Exists(directory))
		{
			return;
		}
		List<string> list = Directory.EnumerateFiles(directory).ToList();
		foreach (string item in list)
		{
			string fileName = Path.GetFileName(item);
			if (!nameToPathDictionary.ContainsKey(fileName))
			{
				nameToPathDictionary[fileName] = item;
			}
		}
	}

	public string GetPath(string viLibName, QualifiedName target)
	{
		if (!viLibName.StartsWith("vi.lib_"))
		{
			X3Log.DebugLog.Assert(condition: false, " viLibName " + viLibName + " does not start with ViLibPrefix vi.lib_");
			return null;
		}
		string text = viLibName.Substring("vi.lib_".Length);
		if (!Enumerable.Contains(_viLibStrings, text))
		{
			X3Log.DebugLog.Assert(condition: false, " Unexpected viLibTarget " + text);
			return null;
		}
		string text2 = target.ToString();
		if (Application.Current.IsRunningOutOfBrowser || OperatingSystem.IsBrowser())
		{
			Dictionary<string, string> dictionary = _targetToDictionary[text];
			if (dictionary.ContainsKey(text2))
			{
				return dictionary[text2];
			}
			return null;
		}
		return Path.Combine(new string[4]
		{
			Pseudopaths.LEGOBlocksDirectory,
			"VIs",
			text,
			text2
		});
	}
}
