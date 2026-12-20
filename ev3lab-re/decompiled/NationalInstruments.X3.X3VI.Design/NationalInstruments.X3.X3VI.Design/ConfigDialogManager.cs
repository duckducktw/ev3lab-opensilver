using System;
using System.Windows.Input;
using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.Shared;
using NationalInstruments.X3.X3VI.Design.View.Lobby;
using NationalInstruments.X3.X3VI.Design.ViewModel.App;

namespace NationalInstruments.X3.X3VI.Design;

[PartMetadata("ForRootCatalog", null)]
[Export(typeof(ConfigDialogManager))]
public class ConfigDialogManager : UserControl
{
	private const double WhatsNewDefaultHeight = 500.0;

	private const double WhatsNewDefaultWidth = 800.0;

	private string _softwareUpdateMessage;

	private string _firmwareUpdateMessage;

	private bool _canCheckWhatsNewDialog;

	[Import]
	public ApplicationSettings ApplicationSettings { get; set; }

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	[Import]
	public ConfigItems ConfigItems { get; set; }

	[Import]
	public VersionProvider VersionProvider { get; set; }

	[Import]
	public MultiProjectSupport MultiProjectSupport { get; set; }

	[Import]
	public DeviceModel DeviceModel { get; set; }

	[Import]
	public RootViewModel RootViewModel { get; set; }

	private Version CurrentFirmwareVersion
	{
		get
		{
			string version = string.Empty;
			string market = (ConfigTokens.EducationVersion ? "E" : "H");
			double parsedVersion = 0.0;
			DeviceModel.ParseVersionFromFilePath(DeviceModel.MostRecentFirmwareFile(), ".bin", ref version, ref market, ref parsedVersion);
			return new Version(version);
		}
	}

	public void TryShowConfigDialogs(bool performWebChecks)
	{
		if (CheckKillSwitch() || CheckMinimumVersion() || !performWebChecks)
		{
			return;
		}
		_canCheckWhatsNewDialog = true;
		((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
		{
			DoAutoUpdateCheckIfAllowed();
			if (CanShowWhatsNewDialog(calledFromMenu: false))
			{
				ShowWhatsNewDialog();
			}
			CommandManager.InvalidateRequerySuggested();
		}));
	}

	private bool CheckKillSwitch()
	{
		if (Convert.ToBoolean(Convert.ToInt16(ConfigItems.KillSwitch)))
		{
			PresentExitMessage(ConfigItems.KillSwitchText);
			return true;
		}
		return false;
	}

	private bool CheckMinimumVersion()
	{
		Version.TryParse(ConfigItems.MinimumVersion, out Version result);
		if (result != null && result > VersionProvider.Version)
		{
			PresentExitMessage(ConfigItems.MinimumVersionText);
			return true;
		}
		return false;
	}

	private void PresentExitMessage(string errorMessage)
	{
		X3Log.DebugLog.WriteLine("In PresentExitMessage: {0}", errorMessage);
		((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
		{
			MessageDialog.ShowError(errorMessage, GeneralEditor.OkButton, () =>
			{
				MultiProjectSupport.DoShutdown();
			});
		}));
	}

	private void DoAutoUpdateCheckIfAllowed()
	{
		if (ApplicationSettings.AutoUpdateEnabled)
		{
			CheckForUpdates(calledFromMenu: false);
		}
	}

	public void CheckForUpdates(bool calledFromMenu)
	{
		_softwareUpdateMessage = MessagesWarningsErrors.UpdateCheckError;
		_firmwareUpdateMessage = MessagesWarningsErrors.UpdateCheckError;
		bool flag = CheckForSoftwareUpdates();
		bool flag2 = CheckForFirmwareUpdates();
		if (calledFromMenu || flag || flag2)
		{
			ShowAvailableUpdates(flag, flag2);
		}
	}

	private bool CheckForSoftwareUpdates()
	{
		Version.TryParse(ConfigItems.SoftwareLatestVersion, out Version result);
		Version version = VersionProvider.Version;
		if (result != null)
		{
			_softwareUpdateMessage = MessagesWarningsErrors.UpdateCheckNoUpdatesAvailable;
			if (result > version)
			{
				_softwareUpdateMessage = MLS.SoftwareUpdateCheckUpdatesAvailableLinkText;
				return true;
			}
		}
		return false;
	}

	private bool CheckForFirmwareUpdates()
	{
		Version.TryParse(ConfigItems.FirmwareLatestVersion, out Version result);
		if (result != null)
		{
			_firmwareUpdateMessage = MessagesWarningsErrors.UpdateCheckNoUpdatesAvailable;
			if (result > CurrentFirmwareVersion)
			{
				_firmwareUpdateMessage = MLS.FirmwareUpdateCheckUpdatesAvailableLinkText;
				return true;
			}
		}
		return false;
	}

	private void ShowAvailableUpdates(bool softwareUpdateAvailable, bool firmwareUpdateAvailable)
	{
		SoftwareUpdateCheckResultControl softwareUpdateCheckResultControl = new SoftwareUpdateCheckResultControl();
		string softwareUpdateURL = ConfigItems.SoftwareUpdateURL;
		string firmwareUpdateURL = ConfigItems.FirmwareUpdateURL;
		if (_softwareUpdateMessage.Equals(MessagesWarningsErrors.UpdateCheckError) || _firmwareUpdateMessage.Equals(MessagesWarningsErrors.UpdateCheckError))
		{
			softwareUpdateCheckResultControl.UpdateCheckResultText = MessagesWarningsErrors.UpdateCheckError;
		}
		else if (softwareUpdateAvailable && firmwareUpdateAvailable)
		{
			softwareUpdateCheckResultControl.UpdateCheckResultText = MLS.UpdateMultipleChecksUpdatesAvailable;
			softwareUpdateCheckResultControl.SoftwareLinkUriString = softwareUpdateURL;
			((ContentControl)softwareUpdateCheckResultControl._softwareHyperlinkButton).Content = _softwareUpdateMessage;
			softwareUpdateCheckResultControl.FirmwareLinkUriString = firmwareUpdateURL;
			((ContentControl)softwareUpdateCheckResultControl._firmwareHyperlinkButton).Content = _firmwareUpdateMessage;
		}
		else if (softwareUpdateAvailable)
		{
			softwareUpdateCheckResultControl.UpdateCheckResultText = MLS.UpdateSingleCheckUpdatesAvailable;
			softwareUpdateCheckResultControl.SoftwareLinkUriString = softwareUpdateURL;
			((ContentControl)softwareUpdateCheckResultControl._softwareHyperlinkButton).Content = _softwareUpdateMessage;
		}
		else if (firmwareUpdateAvailable)
		{
			softwareUpdateCheckResultControl.UpdateCheckResultText = MLS.UpdateSingleCheckUpdatesAvailable;
			softwareUpdateCheckResultControl.FirmwareLinkUriString = firmwareUpdateURL;
			((ContentControl)softwareUpdateCheckResultControl._firmwareHyperlinkButton).Content = _firmwareUpdateMessage;
		}
		else
		{
			softwareUpdateCheckResultControl.UpdateCheckResultText = MessagesWarningsErrors.UpdateCheckNoUpdatesAvailable;
		}
		MessageDialog.ShowMessage((UIElement)(object)softwareUpdateCheckResultControl);
	}

	public bool CanShowWhatsNewDialog(bool calledFromMenu)
	{
		if (!_canCheckWhatsNewDialog)
		{
			return false;
		}
		bool flag = calledFromMenu;
		if (!calledFromMenu)
		{
			if (!(((ContentControl)RootViewModel.RootViewSelectedTab).Content is Lobby))
			{
				return false;
			}
			flag = !PreferencesManager.WhatsNewCheckBoxChecked;
		}
		if (ConfiguredValueUtilities.TryParseUserValueString(ConfigItems.WhatsNewUpdateVersion, BuiltinDataType.Int16, out var value))
		{
			int num = (short)value;
			if (num <= 0)
			{
				return false;
			}
			if (num > PreferencesManager.WhatsNewUpdateVersion)
			{
				PreferencesManager.WhatsNewCheckBoxChecked = false;
				flag = true;
			}
			PreferencesManager.WhatsNewUpdateVersion = num;
		}
		if (ConfiguredValueUtilities.TryParseUserValueString(ConfigItems.WhatsNewShowTeacherOnly, BuiltinDataType.Boolean, out var value2))
		{
			bool flag2 = (bool)value2;
			if (flag && flag2 && !ConfigTokens.TeacherVersion)
			{
				flag = false;
			}
		}
		return flag;
	}

	public void ShowWhatsNewDialog()
	{
		string whatsNewUri = ConfigItems.WhatsNewURL;
		string whatsNewTitle = ((!string.IsNullOrEmpty(ConfigItems.WhatsNewTitle)) ? ConfigItems.WhatsNewTitle : WhatsNewDialog.WhatsNewDefaultTitle);
		string whatsNewCheckBoxText = ((!string.IsNullOrEmpty(ConfigItems.WhatsNewDontShowAgainText)) ? ConfigItems.WhatsNewDontShowAgainText : WhatsNewDialog.WhatsNewDefaultDoNotShowAgainText);
		((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
		{
			ToolChildWindow toolChildWindow = new ToolChildWindow();
			WhatsNew content = new WhatsNew(whatsNewUri, whatsNewTitle, whatsNewCheckBoxText, 800.0, 500.0, PreferencesManager.WhatsNewCheckBoxChecked);
			toolChildWindow.ShowAndInitWindow(content);
		}));
	}
}
