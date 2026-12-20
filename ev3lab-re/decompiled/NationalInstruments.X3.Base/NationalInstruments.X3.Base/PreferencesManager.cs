using System.ComponentModel;
using System.ComponentModel.Composition;
using NationalInstruments.Core;

namespace NationalInstruments.X3.Base;

[PartMetadata("ForRootCatalog", null)]
[Export]
public class PreferencesManager : INotifyPropertyChanged
{
	public const string ShowContextHelpPropertyName = "ShowContextHelp";

	private const string ContextHelpPositioningInfoPreferenceName = "ContextHelpPositioningInfo";

	private const string LanguageToUseAtStartupPreferenceName = "LanguageToUseAtStartup";

	private const string MuteLobbySoundPreferenceName = "MuteLobbySound";

	private const string InitialDirectoryPreferenceName = "InitialDirectory";

	private const string EducationVersionPreferenceName = "EducationVersion";

	private const string DataloggingVersionPreferenceName = "DataloggingVersion";

	private const string TeacherVersionPreferenceName = "TeacherVersion";

	private const string AutoUpdatePreferenceName = "AutoUpdate";

	private const string WhatsNewUpdateVersionString = "WhatsNewUpdateVersion";

	private const string WhatsNewCheckBoxCheckedString = "WhatsNewCheckBoxChecked";

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	public bool ShowContextHelp
	{
		get
		{
			return PreferencesHelper.GetPreference(GetType(), "ShowContextHelp", defaultValue: false);
		}
		set
		{
			if (value != ShowContextHelp)
			{
				PreferencesHelper.SetPreference(GetType(), "ShowContextHelp", value);
				NotifyPropertyChanged("ShowContextHelp");
			}
		}
	}

	public ContextHelpPositioningInfo? ContextHelpPositioningInfo
	{
		get
		{
			return PreferencesHelper.GetPreference<ContextHelpPositioningInfo?>(GetType(), "ContextHelpPositioningInfo", null);
		}
		set
		{
			PreferencesHelper.SetPreference(GetType(), "ContextHelpPositioningInfo", value);
		}
	}

	public string LanguageToUseAtStartup
	{
		get
		{
			return PreferencesHelper.GetPreference(GetType(), "LanguageToUseAtStartup", string.Empty);
		}
		set
		{
			PreferencesHelper.SetPreference(GetType(), "LanguageToUseAtStartup", value);
		}
	}

	public bool MuteLobbySound
	{
		get
		{
			return PreferencesHelper.GetPreference(GetType(), "MuteLobbySound", defaultValue: false);
		}
		set
		{
			PreferencesHelper.SetPreference(GetType(), "MuteLobbySound", value);
		}
	}

	public string InitialDirectory
	{
		get
		{
			return PreferencesHelper.GetPreference(GetType(), "InitialDirectory", string.Empty);
		}
		set
		{
			PreferencesHelper.SetPreference(GetType(), "InitialDirectory", value);
		}
	}

	public bool EducationVersion
	{
		get
		{
			return EducationVersionStatic;
		}
		set
		{
			EducationVersionStatic = value;
		}
	}

	public static bool EducationVersionStatic
	{
		get
		{
			return PreferencesHelper.GetPreference(typeof(PreferencesManager), "EducationVersion", defaultValue: true);
		}
		set
		{
			PreferencesHelper.SetPreference(typeof(PreferencesManager), "EducationVersion", value);
		}
	}

	public bool DataloggingVersion
	{
		get
		{
			return DataloggingVersionStatic;
		}
		set
		{
			DataloggingVersionStatic = value;
		}
	}

	public static bool DataloggingVersionStatic
	{
		get
		{
			return PreferencesHelper.GetPreference(typeof(PreferencesManager), "DataloggingVersion", defaultValue: true);
		}
		set
		{
			PreferencesHelper.SetPreference(typeof(PreferencesManager), "DataloggingVersion", value);
		}
	}

	public bool TeacherVersion
	{
		get
		{
			return TeacherVersionStatic;
		}
		set
		{
			TeacherVersionStatic = value;
		}
	}

	public static bool TeacherVersionStatic
	{
		get
		{
			return PreferencesHelper.GetPreference(typeof(PreferencesManager), "TeacherVersion", defaultValue: true);
		}
		set
		{
			PreferencesHelper.SetPreference(typeof(PreferencesManager), "TeacherVersion", value);
		}
	}

	public bool? AutoUpdate
	{
		get
		{
			return AutoUpdateStatic;
		}
		set
		{
			AutoUpdateStatic = value;
		}
	}

	public static bool? AutoUpdateStatic
	{
		get
		{
			return PreferencesHelper.GetPreference<bool?>(typeof(PreferencesManager), "AutoUpdate", null);
		}
		set
		{
			PreferencesHelper.SetPreference(typeof(PreferencesManager), "AutoUpdate", value);
		}
	}

	public static int WhatsNewUpdateVersion
	{
		get
		{
			return PreferencesHelper.GetPreference(typeof(int), "WhatsNewUpdateVersion", 0);
		}
		set
		{
			PreferencesHelper.SetPreference(typeof(int), "WhatsNewUpdateVersion", value);
		}
	}

	public static bool WhatsNewCheckBoxChecked
	{
		get
		{
			return PreferencesHelper.GetPreference(typeof(bool), "WhatsNewCheckBoxChecked", defaultValue: false);
		}
		set
		{
			PreferencesHelper.SetPreference(typeof(bool), "WhatsNewCheckBoxChecked", value);
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void NotifyPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
