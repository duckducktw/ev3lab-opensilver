using System;
using System.Collections.Generic;

namespace NationalInstruments.X3.Shared;

public static class X3PreferencesHelper
{
	private static string _uniquifyingSuffix = string.Empty;

	private static bool _tooLateToSetUniquifyingSuffix = false;

	private static Dictionary<string, object> _inMemoryPreferences = new Dictionary<string, object>();

	private static IIsolatedStorageManager _isolatedStorageManager = new IsolatedStorageDataContractSerializer();

	private static string UniquifyingSuffix
	{
		get
		{
			_tooLateToSetUniquifyingSuffix = true;
			return _uniquifyingSuffix;
		}
		set
		{
			if (!_tooLateToSetUniquifyingSuffix)
			{
				_tooLateToSetUniquifyingSuffix = true;
				_uniquifyingSuffix = value;
			}
		}
	}

	public static bool InMemoryOnly { get; set; }

	public static void SetInstallationSpecificSuffix(string suffix)
	{
		UniquifyingSuffix = "{2AC2756B-DBF2-4E5C-AF87-CDD3D93C1CD0}" + suffix;
	}

	public static void InitializeIsolatedStoragePathWithoutExtension(string path)
	{
		_isolatedStorageManager.InitializeStoragePathWithoutExtension(path);
	}

	public static void ClearInMemoryPreferences()
	{
		_inMemoryPreferences.Clear();
	}

	public static void SetPreference(Type qualifier, string optionName, object serializableParameter)
	{
		if (string.IsNullOrEmpty(optionName))
		{
			throw new ArgumentNullException("optionName");
		}
		if (serializableParameter == null)
		{
			throw new ArgumentNullException("serializableParameter");
		}
		string text = string.Empty;
		if ((object)qualifier != null)
		{
			text = qualifier.FullName;
		}
		text += optionName;
		text += UniquifyingSuffix;
		if (InMemoryOnly)
		{
			_inMemoryPreferences[text] = serializableParameter;
			return;
		}
		_isolatedStorageManager.Settings[text] = serializableParameter;
		_isolatedStorageManager.Save();
	}

	public static bool ClearPreference(Type qualifier, string optionName)
	{
		if (string.IsNullOrEmpty(optionName))
		{
			throw new ArgumentNullException("optionName");
		}
		string text = string.Empty;
		if ((object)qualifier != null)
		{
			text = qualifier.FullName;
		}
		text += optionName;
		text += UniquifyingSuffix;
		bool result;
		if (InMemoryOnly)
		{
			result = _inMemoryPreferences.Remove(text);
		}
		else
		{
			result = _isolatedStorageManager.Settings.Remove(text);
			_isolatedStorageManager.Save();
		}
		return result;
	}

	public static T GetPreference<T>(Type qualifier, string optionName, T defaultValue)
	{
		if (string.IsNullOrEmpty(optionName))
		{
			throw new ArgumentNullException("optionName");
		}
		string text = string.Empty;
		if ((object)qualifier != null)
		{
			text = qualifier.FullName;
		}
		text += optionName;
		text += UniquifyingSuffix;
		if (InMemoryOnly)
		{
			object value = null;
			if (_inMemoryPreferences.TryGetValue(text, out value))
			{
				return (T)value;
			}
		}
		else
		{
			object value2 = null;
			if (_isolatedStorageManager.Settings.TryGetValue(text, out value2))
			{
				return (T)value2;
			}
		}
		return defaultValue;
	}
}
