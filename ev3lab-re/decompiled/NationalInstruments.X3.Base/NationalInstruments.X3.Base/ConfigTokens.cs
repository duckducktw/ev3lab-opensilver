using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.IO;
using System.Windows;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.Base;

[PartMetadata("ForRootCatalog", null)]
[Export(typeof(ConfigTokens))]
public class ConfigTokens
{
	public bool EducationVersion { get; set; }

	public static bool DataloggingVersion { get; set; }

	public bool DeveloperMode { get; set; }

	public bool AssertOnProjectLeaks { get; set; }

	public bool SimpleLobby { get; set; }

	public bool HideWebBrowser { get; set; }

	public bool DisableExecutionHighlighting { get; set; }

	public bool ForceActivityMinimized { get; set; }

	public bool TeacherVersion { get; set; }

	public string SocketServerPort { get; set; }

	public Guid SocketServerSharedSecret { get; set; }

	public string WebServerPort { get; set; }

	public string RootDirectoryAbsolutePath { get; set; }

	public bool InstallationLocationIsCaseSensitive { get; set; }

	public string CrashReportPath { get; set; }

	public string DefaultBrickType { get; set; }

	public bool EnableFakePBrick { get; set; }

	public bool EnableFakeNXT { get; set; }

	public bool ComplexGhostBlocks { get; set; }

	public float AnimationTimeInMS { get; set; }

	public string LEGOActivityPrivateKey { get; set; }

	public bool DisableToolTips { get; set; }

	public string DefaultLanguageString { get; set; }

	public bool BlocksXmlForTheWin { get; set; }

	public bool ThirdPartyControls { get; set; }

	public bool Wingdings { get; set; }

	public string SoftwareUpdateUrlOverride { get; set; }

	public string FirmwareLatestUpdateUrlOverride { get; set; }

	public string FirmwareCheckUpdateUrlOverride { get; set; }

	public bool AllowOver30MB { get; set; }

	public int PrintSlideTimeMS { get; set; }

	public bool LoadAndUnloadEV3ProjectAtLaunch { get; set; }

	public bool CreateAndRelinquishX3ProjectInstanceAtLaunch { get; set; }

	public bool DisableX3ProjectInstanceReuse { get; set; }

	public Version VersionToReportToUpdateServiceHack { get; set; }

	public bool AbsolutelyDisableAutoUpdateSystem { get; set; }

	public bool DisableFirmwareUpdateCheck { get; set; }

	public bool DiskImagesAndVideos { get; set; }

	public bool ShowTemplateSizes { get; set; }

	public bool EditableThirdPartyControls { get; set; }

	public string ExplicitFontFallbackOverride { get; set; }

	public string ExplicitFontPathOnDiskAndFamilyName { get; set; }

	public string ExplicitPostscriptFontNameAndFamilyName { get; set; }

	public bool DoVectorPrinting { get; set; }

	public ConfigTokens()
	{
		SetDefaults();
		if (!Application.Current.IsRunningOutOfBrowser)
		{
			EducationVersion = true;
			TeacherVersion = true;
			DataloggingVersion = false;
			if (OperatingSystem.IsBrowser())
			{
				DataloggingVersion = true;
				SocketServerPort = "0";
				WebServerPort = "0";
				RootDirectoryAbsolutePath = "/LEGO/MINDSTORMS EV3";
				CrashReportPath = "";
				DefaultBrickType = "EV3";
				AnimationTimeInMS = 200f;
				PrintSlideTimeMS = 0;
			}
			return;
		}
		string andEnsurePathToLauncherCommincationFile = Helpers.GetAndEnsurePathToLauncherCommincationFile("x3ini_40566762-4CB3-4726-AC48-40723862C499");
		string andEnsurePathToLauncherCommincationFile2 = Helpers.GetAndEnsurePathToLauncherCommincationFile("x3config_40566762-4CB3-4726-AC48-40723862C499");
		List<string> list = new List<string> { andEnsurePathToLauncherCommincationFile, andEnsurePathToLauncherCommincationFile2 };
		foreach (string item in list)
		{
			if (File.Exists(item))
			{
				using (FileStream s = File.OpenRead(item))
				{
					ConfigTokensUtility.GetPropertiesFromStream(this, s);
				}
				if (!Profiling.IsProfiling)
				{
					File.Delete(item);
				}
			}
		}
		string path = Pseudopaths.AbsolutizePathCore(Pseudopaths.EducationFilePath, RootDirectoryAbsolutePath, educationVersion: false);
		string path2 = Pseudopaths.AbsolutizePathCore(Pseudopaths.DeveloperFilePath, RootDirectoryAbsolutePath, educationVersion: false);
		string path3 = Pseudopaths.AbsolutizePathCore(Pseudopaths.TeacherFilePath, RootDirectoryAbsolutePath, educationVersion: false);
		string path4 = Pseudopaths.AbsolutizePathCore(Pseudopaths.DataloggingFilePath, RootDirectoryAbsolutePath, educationVersion: false);
		EducationVersion = DetermineIfEducationVersion(File.Exists(path), File.Exists(path2));
		TeacherVersion = DetermineIfTeacherVersion(File.Exists(path3), File.Exists(path2));
		DataloggingVersion = DetermineIfDataloggingVersion(File.Exists(path4), File.Exists(path2));
		X3Localizer.HasDatalogging = DataloggingVersion;
	}

	private void SetDefaults()
	{
		DeveloperMode = false;
		ComplexGhostBlocks = false;
		DefaultLanguageString = "en-US";
		InstallationLocationIsCaseSensitive = true;
		EducationVersion = false;
		DataloggingVersion = false;
		AbsolutelyDisableAutoUpdateSystem = false;
		BlocksXmlForTheWin = true;
		LoadAndUnloadEV3ProjectAtLaunch = false;
		CreateAndRelinquishX3ProjectInstanceAtLaunch = true;
		DisableX3ProjectInstanceReuse = false;
	}

	public static bool DetermineIfDataloggingVersion(bool dataloggingResourceFileExists, bool developerResourceFileExists)
	{
		if (dataloggingResourceFileExists && developerResourceFileExists)
		{
			return PreferencesManager.DataloggingVersionStatic;
		}
		return dataloggingResourceFileExists;
	}

	public static bool DetermineIfEducationVersion(bool educationResourceFileExists, bool developerResourceFileExists)
	{
		if (educationResourceFileExists && developerResourceFileExists)
		{
			return PreferencesManager.EducationVersionStatic;
		}
		return educationResourceFileExists;
	}

	public static bool DetermineIfTeacherVersion(bool teacherResourceFileExists, bool developerResourceFileExists)
	{
		if (teacherResourceFileExists && developerResourceFileExists)
		{
			return PreferencesManager.TeacherVersionStatic;
		}
		return teacherResourceFileExists;
	}
}
