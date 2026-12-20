using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace NationalInstruments.X3.Shared;

public class IsolatedStorageJson : IIsolatedStorageManager
{
	private JsonSerializer _jsonSerializer;

	private string _storagePath;

	private Dictionary<string, object> _settings;

	public Dictionary<string, object> Settings
	{
		get
		{
			LoadIfNecessary();
			return _settings;
		}
	}

	public IsolatedStorageJson()
	{
		_jsonSerializer = Helpers.CreateJsonSerializerAutoTypeNameHandling();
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
		_storagePath = storagePathWithoutExtension + ".json";
	}

	private void ThrowIfUninitialized()
	{
		if (_storagePath == null)
		{
			throw new InvalidOperationException("IsolatedStorageJson is being used without being initialized.");
		}
	}

	private void LoadIfNecessary()
	{
		ThrowIfUninitialized();
		if (_settings != null)
		{
			return;
		}
		if (File.Exists(_storagePath))
		{
			try
			{
				using StreamReader reader = new StreamReader(_storagePath);
				using JsonTextReader reader2 = new JsonTextReader(reader);
				_settings = _jsonSerializer.Deserialize<Dictionary<string, object>>(reader2);
			}
			catch (JsonException exception)
			{
				X3Log.DebugLog.ReportError(exception, "Error loading Json");
			}
			catch (IOException exception2)
			{
				X3Log.DebugLog.ReportError(exception2, "Error loading Json");
			}
		}
		if (_settings == null)
		{
			_settings = new Dictionary<string, object>();
		}
	}

	public void Save()
	{
		LoadIfNecessary();
		string directoryName = Path.GetDirectoryName(_storagePath);
		if (!Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		try
		{
			using StreamWriter textWriter = new StreamWriter(_storagePath);
			using JsonTextWriter jsonWriter = new JsonTextWriter(textWriter);
			_jsonSerializer.Serialize(jsonWriter, Settings);
		}
		catch (JsonException exception)
		{
			X3Log.DebugLog.ReportError(exception, "Error saving Json");
		}
		catch (IOException exception2)
		{
			X3Log.DebugLog.ReportError(exception2, "Error saving Json");
		}
	}
}
