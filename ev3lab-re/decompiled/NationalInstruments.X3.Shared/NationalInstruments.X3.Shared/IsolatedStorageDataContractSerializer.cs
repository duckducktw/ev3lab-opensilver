using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace NationalInstruments.X3.Shared;

public class IsolatedStorageDataContractSerializer : IIsolatedStorageManager
{
	private string _storagePath;

	private object _fileLock = new object();

	private Dictionary<string, object> _settings;

	public Dictionary<string, object> Settings
	{
		get
		{
			LoadIfNecessary();
			return _settings;
		}
	}

	public void InitializeStoragePathWithoutExtension(string storagePathWithoutExtension)
	{
		if (storagePathWithoutExtension == null)
		{
			throw new ArgumentNullException("storagePath");
		}
		if (_storagePath != null)
		{
			throw new InvalidOperationException("Initialize can only be called once");
		}
		_storagePath = storagePathWithoutExtension + ".xml";
	}

	private void ThrowIfUninitialized()
	{
		if (_storagePath == null)
		{
			throw new InvalidOperationException("IsolatedStorageDataContractSerializer is being used without being initialized.");
		}
	}

	private void LoadIfNecessary()
	{
		ThrowIfUninitialized();
		if (_settings != null)
		{
			return;
		}
		try
		{
			if (File.Exists(_storagePath))
			{
				lock (_fileLock)
				{
					using FileStream fileStream = new FileStream(_storagePath, FileMode.Open);
					using StreamReader streamReader = new StreamReader(fileStream);
					if (!streamReader.EndOfStream)
					{
						string text = streamReader.ReadLine();
						char[] separator = new char[1];
						IEnumerable<Type> knownTypes = from t in text.Split(separator)
							select Type.GetType(t, throwOnError: false) into t
							where (object)t != null
							select t;
						fileStream.Position = text.Length + Environment.NewLine.Length;
						DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(Dictionary<string, object>), knownTypes);
						_settings = (Dictionary<string, object>)dataContractSerializer.ReadObject(fileStream);
					}
				}
			}
		}
		catch (Exception exception)
		{
			X3Log.DebugLog.ReportError(exception, "Error loading preferences");
		}
		if (_settings == null)
		{
			_settings = new Dictionary<string, object>();
		}
	}

	public void Save()
	{
		LoadIfNecessary();
		try
		{
			string directoryName = Path.GetDirectoryName(_storagePath);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			lock (_fileLock)
			{
				using FileStream fileStream = new FileStream(_storagePath, FileMode.Create);
				using MemoryStream memoryStream = new MemoryStream();
				IEnumerable<Type> enumerable = (from t in _settings.Values
					select t.GetType() into t
					where !t.IsPrimitive && (object)t != typeof(string)
					select t).Distinct();
				string text = string.Join("\0", enumerable.Select((Type t) => t.AssemblyQualifiedName));
				byte[] bytes = Encoding.UTF8.GetBytes(text + Environment.NewLine);
				memoryStream.Write(bytes, 0, bytes.Length);
				DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(Dictionary<string, object>), enumerable);
				dataContractSerializer.WriteObject(memoryStream, _settings);
				bytes = memoryStream.ToArray();
				fileStream.Write(bytes, 0, bytes.Length);
			}
		}
		catch (Exception exception)
		{
			X3Log.DebugLog.ReportError(exception, "Error saving preferences");
		}
	}
}
