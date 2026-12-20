using System.Collections.Generic;
using System.Xml.Linq;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.Base;

public class Config
{
	public string Locale { get; set; }

	public string SoftwareLatestVersion { get; set; }

	public string SoftwareUpdateURL { get; set; }

	public string FirmwareLatestVersion { get; set; }

	public string FirmwareUpdateURL { get; set; }

	public string MinimumVersion { get; set; }

	public string KillSwitch { get; set; }

	public string MinimumVersionText { get; set; }

	public string KillSwitchText { get; set; }

	public string WhatsNewTitle { get; set; }

	public string WhatsNewUpdateVersion { get; set; }

	public string WhatsNewDontShowAgainText { get; set; }

	public string WhatsNewURL { get; set; }

	public string WhatsNewShowTeacherOnly { get; set; }

	public string HelpContents { get; set; }

	public string HelpSupport { get; set; }

	public string CookiePolicy { get; set; }

	public string PrivacyPolicy { get; set; }

	public string CommunityShareURL { get; set; }

	public string GiveFeedbackURL { get; set; }

	public string UserGuideURL { get; set; }

	public Config(XDocument xDocument)
	{
		Dictionary<string, string> items = ConfigItemsUtility.CreateDictionaryFromXElementKeyValuePairs(xDocument.Element("config").Element("app-specifics").Elements());
		Locale = xDocument.Element("config").Element("defaults").Element("locale")
			.Value;
		SoftwareLatestVersion = ConfigItemsUtility.GetItemForKey("availableAppVersion", items);
		SoftwareUpdateURL = ConfigItemsUtility.GetItemForKey("appUpdateURL", items);
		FirmwareLatestVersion = ConfigItemsUtility.GetItemForKey("availableFirmwareVersion", items);
		FirmwareUpdateURL = ConfigItemsUtility.GetItemForKey("firmwareUpdateURL", items);
		MinimumVersion = ConfigItemsUtility.GetItemForKey("minimumVersion", items);
		KillSwitch = ConfigItemsUtility.GetItemForKey("killSwitch", items);
		MinimumVersionText = ConfigItemsUtility.GetItemForKey("minimumVersionText", items);
		KillSwitchText = ConfigItemsUtility.GetItemForKey("killSwitchText", items);
		WhatsNewTitle = ConfigItemsUtility.GetItemForKey("whatsNewTitle", items);
		WhatsNewUpdateVersion = ConfigItemsUtility.GetItemForKey("whatsNewUpdateVersion", items);
		WhatsNewDontShowAgainText = ConfigItemsUtility.GetItemForKey("whatsNewDontShowAgainText", items);
		WhatsNewURL = ConfigItemsUtility.GetItemForKey("whatsNewURL", items);
		WhatsNewShowTeacherOnly = ConfigItemsUtility.GetItemForKey("whatsNewTeacherOnly", items);
		HelpContents = ConfigItemsUtility.GetItemForKey("helpcontents", items);
		HelpSupport = ConfigItemsUtility.GetItemForKey("helpSupport", items);
		CookiePolicy = ConfigItemsUtility.GetItemForKey("cookiePolicy", items);
		PrivacyPolicy = ConfigItemsUtility.GetItemForKey("privacyPolicy", items);
		CommunityShareURL = ConfigItemsUtility.GetItemForKey("share", items);
		GiveFeedbackURL = ConfigItemsUtility.GetItemForKey("feedback", items);
		UserGuideURL = ConfigItemsUtility.GetItemForKey("userGuide", items);
	}
}
