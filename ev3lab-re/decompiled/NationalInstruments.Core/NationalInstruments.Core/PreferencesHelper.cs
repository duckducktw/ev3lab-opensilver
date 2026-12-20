using System;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.Core;

public static class PreferencesHelper
{
	public static bool InMemoryOnly
	{
		get
		{
			return X3PreferencesHelper.InMemoryOnly;
		}
		set
		{
			X3PreferencesHelper.InMemoryOnly = value;
		}
	}

	public static void SetInstallationSpecificSuffix(string suffix)
	{
		X3PreferencesHelper.SetInstallationSpecificSuffix(suffix);
	}

	public static void InitializeIsolatedStoragePathWithoutExtension(string path)
	{
		X3PreferencesHelper.InitializeIsolatedStoragePathWithoutExtension(path);
	}

	public static void ClearInMemoryPreferences()
	{
		X3PreferencesHelper.ClearInMemoryPreferences();
	}

	public static void SetPreference(Type qualifier, string optionName, object serializableParameter)
	{
		X3PreferencesHelper.SetPreference(qualifier, optionName, serializableParameter);
	}

	public static bool ClearPreference(Type qualifier, string optionName)
	{
		return X3PreferencesHelper.ClearPreference(qualifier, optionName);
	}

	public static T GetPreference<T>(Type qualifier, string optionName, T defaultValue)
	{
		return X3PreferencesHelper.GetPreference(qualifier, optionName, defaultValue);
	}
}
