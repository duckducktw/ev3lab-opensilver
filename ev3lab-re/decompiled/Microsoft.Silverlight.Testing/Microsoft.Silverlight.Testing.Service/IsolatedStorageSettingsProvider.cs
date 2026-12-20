using System;
using System.Collections.Generic;
using System.IO.IsolatedStorage;
using Microsoft.Silverlight.Testing.Harness;

namespace Microsoft.Silverlight.Testing.Service;

public class IsolatedStorageSettingsProvider : SettingsProvider
{
	private const string TestFrameworkSettingsKeyName = "_TestFx_Settings";

	private IsolatedStorageSettings _settings;

	public IsolatedStorageSettingsProvider(TestServiceProvider testService)
		: base(testService, "Isolated Storage Settings")
	{
		SourceName = "Local application storage";
	}

	public override void Initialize()
	{
		InitializeSettings();
		base.Initialize();
	}

	public override void SaveSettings(Action<ServiceResult> callback)
	{
		ServiceResult obj;
		try
		{
			if (_settings != null)
			{
				_settings.Save();
			}
			obj = null;
		}
		catch (IsolatedStorageException except)
		{
			obj = ServiceResult.CreateExceptionalResult(except);
		}
		callback(obj);
	}

	private void LoadSettings()
	{
		if (_settings == null)
		{
			return;
		}
		IDictionary<string, string> dictionary = (IDictionary<string, string>)_settings["_TestFx_Settings"];
		Settings.Clear();
		foreach (string key in dictionary.Keys)
		{
			Settings[key] = dictionary[key];
		}
	}

	private void InitializeSettings()
	{
		try
		{
			_settings = IsolatedStorageSettings.ApplicationSettings;
			if (_settings.Contains("_TestFx_Settings"))
			{
				LoadSettings();
			}
			else
			{
				_settings["_TestFx_Settings"] = Settings;
			}
			IsReadOnly = false;
		}
		catch (IsolatedStorageException)
		{
		}
	}
}
