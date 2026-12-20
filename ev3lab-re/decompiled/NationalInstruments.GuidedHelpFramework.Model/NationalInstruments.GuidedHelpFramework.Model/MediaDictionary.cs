using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using NationalInstruments.GuidedHelpFramework.Interfaces;
using NationalInstruments.GuidedHelpFramework.Model.Interfaces;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.GuidedHelpFramework.Model;

public class MediaDictionary : IMediaDictionary
{
	private GuidedHelpModel _parent;

	private IRelativePathSupport RelativePathSupport { get; set; }

	private IConfigTokens ConfigTokens { get; set; }

	public long MediaDictionarySize
	{
		get
		{
			long num = 0L;
			foreach (string item in from a in GuidedHelpGenerator.GetSlidesMediaKeyList(_parent.Slides)
				where a != null
				select a)
			{
				if (FileKeyDictionary.ContainsKey(item) && !FileKeyDictionary[item].IsDiskPath)
				{
					num += FileKeyDictionary[item].Data.Length;
				}
			}
			return num;
		}
	}

	public Dictionary<string, DiskPathOrMediaDictionaryData> FileKeyDictionary { get; private set; }

	public Dictionary<string, DiskPathOrMediaDictionaryData> HashDictionary { get; private set; }

	public Dictionary<string, string> HashToFileKeyDictionary { get; private set; }

	public MediaDictionary(GuidedHelpModel parent)
	{
		_parent = parent;
		RelativePathSupport = parent.RelativePathSupport;
		ConfigTokens = parent.ConfigTokens;
		FileKeyDictionary = new Dictionary<string, DiskPathOrMediaDictionaryData>();
		HashDictionary = new Dictionary<string, DiskPathOrMediaDictionaryData>();
		HashToFileKeyDictionary = new Dictionary<string, string>();
	}

	public bool ContainsKey(string fileName)
	{
		if (fileName == null)
		{
			return false;
		}
		return FileKeyDictionary.ContainsKey(fileName);
	}

	public byte[] GetFileData(string fileName)
	{
		if (ContainsKey(fileName))
		{
			DiskPathOrMediaDictionaryData diskPathOrMediaDictionaryData = FileKeyDictionary[fileName];
			if (!diskPathOrMediaDictionaryData.IsDiskPath)
			{
				return diskPathOrMediaDictionaryData.Data;
			}
			string path = RelativePathSupport.AbsolutizeMediaDictionaryPath(diskPathOrMediaDictionaryData.FilePath);
			if (File.Exists(path))
			{
				return File.ReadAllBytes(path);
			}
		}
		return null;
	}

	public Stream GetFileStream(string key)
	{
		if (ContainsKey(key))
		{
			DiskPathOrMediaDictionaryData diskPathOrMediaDictionaryData = FileKeyDictionary[key];
			if (!diskPathOrMediaDictionaryData.IsDiskPath)
			{
				return new MemoryStream(diskPathOrMediaDictionaryData.Data);
			}
			string path = RelativePathSupport.AbsolutizeMediaDictionaryPath(diskPathOrMediaDictionaryData.FilePath);
			if (File.Exists(path))
			{
				return File.OpenRead(path);
			}
		}
		return null;
	}

	private void Add(string fileName, string hash, byte[] data)
	{
		DiskPathOrMediaDictionaryData value = new DiskPathOrMediaDictionaryData(data);
		FileKeyDictionary.Add(fileName, value);
		HashDictionary.Add(hash, value);
		HashToFileKeyDictionary.Add(hash, fileName);
	}

	public string AddFile(string fileName, byte[] data)
	{
		return AddFile(fileName, data, ignoreSizeLimit: false);
	}

	public string AddFile(string fileName, byte[] data, bool ignoreSizeLimit)
	{
		if (fileName == null)
		{
			return null;
		}
		if (!ConfigTokens.AllowOver30MB && MediaDictionarySize + _parent.ProjectMediaSizeHelper.ProjectPropertiesMediaSize + data.Length > 31457280 && !ignoreSizeLimit)
		{
			((DependencyObject)Deployment.Current).Dispatcher.BeginInvoke((Action)(() =>
			{
				MessageDialog.ShowError(MessagesWarningsErrors.ProjectSizeError);
			}));
			return null;
		}
		string text = CryptoHelper.CreateSHA256KeyString(data);
		bool flag = HashDictionary.ContainsKey(text);
		bool flag2 = FileKeyDictionary.ContainsKey(fileName);
		if (!flag && !flag2)
		{
			Add(fileName, text, data);
			return fileName;
		}
		if (!flag)
		{
			string text2 = MakeUniqueFileName(fileName);
			Add(text2, text, data);
			return text2;
		}
		return HashToFileKeyDictionary[text];
	}

	public string AddPath(string key, string filePath)
	{
		filePath = RelativePathSupport.Agnosticize(filePath);
		return AddAgnosticizedPath(key, filePath);
	}

	public string AddAgnosticizedPath(string key, string filePath)
	{
		string text = FileKeyDictionary.Keys.Where((string k) =>
		{
			DiskPathOrMediaDictionaryData diskPathOrMediaDictionaryData = FileKeyDictionary[k];
			return diskPathOrMediaDictionaryData.IsDiskPath && diskPathOrMediaDictionaryData.FilePath == filePath;
		}).FirstOrDefault();
		if (text != null)
		{
			return text;
		}
		bool flag = FileKeyDictionary.ContainsKey(key);
		DiskPathOrMediaDictionaryData value = new DiskPathOrMediaDictionaryData(filePath);
		if (flag)
		{
			string text2 = MakeUniqueFileName(key);
			FileKeyDictionary.Add(text2, value);
			return text2;
		}
		FileKeyDictionary.Add(key, value);
		return key;
	}

	private string MakeUniqueFileName(string fileName)
	{
		int num = 0;
		string text = fileName;
		do
		{
			num++;
			text = Path.GetFileNameWithoutExtension(fileName) + num + Path.GetExtension(fileName);
		}
		while (FileKeyDictionary.ContainsKey(text));
		return text;
	}

	internal void Clear()
	{
		FileKeyDictionary.Clear();
		HashDictionary.Clear();
		HashToFileKeyDictionary.Clear();
	}
}
