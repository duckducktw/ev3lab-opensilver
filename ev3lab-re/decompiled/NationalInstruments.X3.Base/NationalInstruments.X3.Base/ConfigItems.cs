using System.ComponentModel.Composition;

namespace NationalInstruments.X3.Base;

[PartMetadata("ForRootCatalog", null)]
[Export(typeof(ConfigItems))]
public class ConfigItems
{
	[Import]
	public ConfigItemsManager ConfigItemsManager { get; set; }

	public string Locale
	{
		get
		{
			if (string.IsNullOrEmpty(ConfigItemsManager.Config.Locale))
			{
				return ConfigItemsManager.SafeConfig.Locale;
			}
			return ConfigItemsManager.Config.Locale;
		}
	}

	public string SoftwareLatestVersion
	{
		get
		{
			if (string.IsNullOrEmpty(ConfigItemsManager.Config.SoftwareLatestVersion))
			{
				return ConfigItemsManager.SafeConfig.SoftwareLatestVersion;
			}
			return ConfigItemsManager.Config.SoftwareLatestVersion;
		}
	}

	public string SoftwareUpdateURL
	{
		get
		{
			if (string.IsNullOrEmpty(ConfigItemsManager.Config.SoftwareUpdateURL))
			{
				return ConfigItemsManager.SafeConfig.SoftwareUpdateURL;
			}
			return ConfigItemsManager.Config.SoftwareUpdateURL;
		}
	}

	public string FirmwareLatestVersion
	{
		get
		{
			if (string.IsNullOrEmpty(ConfigItemsManager.Config.FirmwareLatestVersion))
			{
				return ConfigItemsManager.SafeConfig.FirmwareLatestVersion;
			}
			return ConfigItemsManager.Config.FirmwareLatestVersion;
		}
	}

	public string FirmwareUpdateURL
	{
		get
		{
			if (string.IsNullOrEmpty(ConfigItemsManager.Config.FirmwareUpdateURL))
			{
				return ConfigItemsManager.SafeConfig.FirmwareUpdateURL;
			}
			return ConfigItemsManager.Config.FirmwareUpdateURL;
		}
	}

	public string MinimumVersion
	{
		get
		{
			if (string.IsNullOrEmpty(ConfigItemsManager.Config.MinimumVersion))
			{
				return ConfigItemsManager.SafeConfig.MinimumVersion;
			}
			return ConfigItemsManager.Config.MinimumVersion;
		}
	}

	public string KillSwitch
	{
		get
		{
			if (string.IsNullOrEmpty(ConfigItemsManager.Config.KillSwitch))
			{
				return ConfigItemsManager.SafeConfig.KillSwitch;
			}
			return ConfigItemsManager.Config.KillSwitch;
		}
	}

	public string MinimumVersionText
	{
		get
		{
			if (string.IsNullOrEmpty(ConfigItemsManager.Config.MinimumVersionText))
			{
				return ConfigItemsManager.SafeConfig.MinimumVersionText;
			}
			return ConfigItemsManager.Config.MinimumVersionText;
		}
	}

	public string KillSwitchText
	{
		get
		{
			if (string.IsNullOrEmpty(ConfigItemsManager.Config.KillSwitchText))
			{
				return ConfigItemsManager.SafeConfig.KillSwitchText;
			}
			return ConfigItemsManager.Config.KillSwitchText;
		}
	}

	public string WhatsNewTitle
	{
		get
		{
			if (string.IsNullOrEmpty(ConfigItemsManager.Config.WhatsNewTitle))
			{
				return ConfigItemsManager.SafeConfig.WhatsNewTitle;
			}
			return ConfigItemsManager.Config.WhatsNewTitle;
		}
	}

	public string WhatsNewUpdateVersion
	{
		get
		{
			if (string.IsNullOrEmpty(ConfigItemsManager.Config.WhatsNewUpdateVersion))
			{
				return ConfigItemsManager.SafeConfig.WhatsNewUpdateVersion;
			}
			return ConfigItemsManager.Config.WhatsNewUpdateVersion;
		}
	}

	public string WhatsNewDontShowAgainText
	{
		get
		{
			if (string.IsNullOrEmpty(ConfigItemsManager.Config.WhatsNewDontShowAgainText))
			{
				return ConfigItemsManager.SafeConfig.WhatsNewDontShowAgainText;
			}
			return ConfigItemsManager.Config.WhatsNewDontShowAgainText;
		}
	}

	public string WhatsNewURL
	{
		get
		{
			if (string.IsNullOrEmpty(ConfigItemsManager.Config.WhatsNewURL))
			{
				return ConfigItemsManager.SafeConfig.WhatsNewURL;
			}
			return ConfigItemsManager.Config.WhatsNewURL;
		}
	}

	public string WhatsNewShowTeacherOnly
	{
		get
		{
			if (string.IsNullOrEmpty(ConfigItemsManager.Config.WhatsNewShowTeacherOnly))
			{
				return ConfigItemsManager.SafeConfig.WhatsNewShowTeacherOnly;
			}
			return ConfigItemsManager.Config.WhatsNewShowTeacherOnly;
		}
	}

	public string HelpContents
	{
		get
		{
			if (string.IsNullOrEmpty(ConfigItemsManager.Config.HelpContents))
			{
				return ConfigItemsManager.SafeConfig.HelpContents;
			}
			return ConfigItemsManager.Config.HelpContents;
		}
	}

	public string HelpSupport
	{
		get
		{
			if (string.IsNullOrEmpty(ConfigItemsManager.Config.HelpSupport))
			{
				return ConfigItemsManager.SafeConfig.HelpSupport;
			}
			return ConfigItemsManager.Config.HelpSupport;
		}
	}

	public string UserGuideURL
	{
		get
		{
			if (string.IsNullOrEmpty(ConfigItemsManager.Config.UserGuideURL))
			{
				return ConfigItemsManager.SafeConfig.UserGuideURL;
			}
			return ConfigItemsManager.Config.UserGuideURL;
		}
	}

	public string CookiePolicy
	{
		get
		{
			if (string.IsNullOrEmpty(ConfigItemsManager.Config.CookiePolicy))
			{
				return ConfigItemsManager.SafeConfig.CookiePolicy;
			}
			return ConfigItemsManager.Config.CookiePolicy;
		}
	}

	public string PrivacyPolicy
	{
		get
		{
			if (string.IsNullOrEmpty(ConfigItemsManager.Config.PrivacyPolicy))
			{
				return ConfigItemsManager.SafeConfig.PrivacyPolicy;
			}
			return ConfigItemsManager.Config.PrivacyPolicy;
		}
	}

	public string CommunityShareURL
	{
		get
		{
			if (string.IsNullOrEmpty(ConfigItemsManager.Config.CommunityShareURL))
			{
				return ConfigItemsManager.SafeConfig.CommunityShareURL;
			}
			return ConfigItemsManager.Config.CommunityShareURL;
		}
	}

	public string GiveFeedbackURL
	{
		get
		{
			if (string.IsNullOrEmpty(ConfigItemsManager.Config.GiveFeedbackURL))
			{
				return ConfigItemsManager.SafeConfig.GiveFeedbackURL;
			}
			return ConfigItemsManager.Config.GiveFeedbackURL;
		}
	}
}
