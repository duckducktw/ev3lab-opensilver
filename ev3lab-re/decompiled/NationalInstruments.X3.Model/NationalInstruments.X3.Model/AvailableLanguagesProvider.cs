using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Globalization;
using System.IO;
using System.Linq;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.Model;

[PartMetadata("ForRootCatalog", null)]
[Export]
public class AvailableLanguagesProvider
{
	private List<string> _installedAvailableLanguages;

	private List<string> _installedUnavailableLanguages;

	private List<string> _installedLanguages;

	[Import]
	public IClient Client { get; set; }

	public IEnumerable<string> InstalledAvailableLanguages
	{
		get
		{
			DoLazyInitialization();
			return _installedAvailableLanguages;
		}
	}

	public IEnumerable<string> InstalledUnavailableLanguages
	{
		get
		{
			DoLazyInitialization();
			return _installedUnavailableLanguages;
		}
	}

	public IEnumerable<string> InstalledLanguages
	{
		get
		{
			DoLazyInitialization();
			return _installedLanguages;
		}
	}

	public static bool IsCultureAvailableFromOperatingSystem(string name)
	{
		try
		{
			CultureInfo cultureInfo = new CultureInfo(name);
			if (cultureInfo.Name != name)
			{
				X3Log.DebugLog.Assert(condition: false, "cultureInfo.Name (" + cultureInfo.Name + ") differs from name (" + name + "), so language cannot be supported");
				return false;
			}
			string displayName = cultureInfo.DisplayName;
			if (displayName == null)
			{
				return false;
			}
		}
		catch (CultureNotFoundException)
		{
			return false;
		}
		return true;
	}

	private void DoLazyInitialization()
	{
		if (_installedLanguages != null)
		{
			return;
		}
		string path = Client.AbsolutizePath(Pseudopaths.LanguagesDirectory);
		if (Directory.Exists(path))
		{
			_installedLanguages = (from t in Directory.EnumerateDirectories(path)
				select Path.GetFileName(t)).ToList();
		}
		else
		{
			_installedLanguages = new List<string>();
		}
		_installedAvailableLanguages = _installedLanguages.Where((string t) => IsCultureAvailableFromOperatingSystem(t)).ToList();
		_installedUnavailableLanguages = _installedLanguages.Except(_installedAvailableLanguages).ToList();
	}
}
