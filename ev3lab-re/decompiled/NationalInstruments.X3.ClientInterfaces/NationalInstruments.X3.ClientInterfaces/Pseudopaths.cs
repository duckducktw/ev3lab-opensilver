using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace NationalInstruments.X3.ClientInterfaces;

public static class Pseudopaths
{
	public const string BlocksXmlFileName = "blocks.xml";

	public const string BlocksMutationXmlFileName = "blocksmutation.xml";

	public const string LEGOModuleFolderName = "LEGO";

	public const string ModuleHelpFolderName = "help";

	public const string ModuleStringsFolderName = "strings";

	public const string BlockImagesFolderName = "images";

	public const string NonLocalizedFolderName = "nonlocalized";

	private static Dictionary<string, string> _languageMapping = new Dictionary<string, string>
	{
		{ "ar", "ar" },
		{ "da", "da-dk" },
		{ "de", "de-de" },
		{ "en-GB", "en-gb" },
		{ "en-US", "en-us" },
		{ "es", "es-ar" },
		{ "fr", "fr-fr" },
		{ "it", "it-it" },
		{ "ja", "ja-jp" },
		{ "ko", "ko-kr" },
		{ "nb-NO", "nb-no" },
		{ "nl", "nl-nl" },
		{ "pt", "pt-br" },
		{ "ru", "ru-ru" },
		{ "sv", "sv-se" },
		{ "zh-Hans", "zh-cn" }
	};

	public static string RootDirectory => "install_guid_{4CEC99BA-000F-4886-AE03-F4795910A926}";

	public static string EducationRetailFolderName => "education_retail_guid_{1C90F292-32F0-4532-A077-357312F1AEB0}";

	public static string EducationFolderName => "Education";

	public static string RetailFolderName => "Retail";

	public static string MacFolderName => "Mac";

	public static string WindowsFolderName => "Windows";

	public static string OOBResourcesDirectory => Path.Combine(RootDirectory, "OOBResources");

	public static string SilverlightOOBResourcesDirectory => Path.Combine(RootDirectory, "Silverlight", "OOBResources");

	public static string ResourcesDirectory => Path.Combine(RootDirectory, "Resources");

	public static string LanguagesDirectory => Path.Combine(RootDirectory, "Silverlight", "Languages");

	public static string EditorHelpDirectory => Path.Combine(new string[4] { RootDirectory, "Resources", "EditorHelp", EducationRetailFolderName });

	public static string BrickResourcesDirectory => Path.Combine(ResourcesDirectory, "BrickResources", EducationRetailFolderName);

	public static string BlocksDirectory => Path.Combine(RootDirectory, "Resources", "Blocks");

	public static string LEGOBlocksDirectory => Path.Combine(new string[4] { RootDirectory, "Resources", "Blocks", "LEGO" });

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Plugins", Justification = "TODO")]
	public static string PluginsCommonDirectory => Path.Combine(RootDirectory, "Silverlight", "Plugins");

	public static string ToolsCommonDirectory => Path.Combine(RootDirectory, "Silverlight", "Tools");

	public static string PluginsEducationRetailSpecificDirectory => Path.Combine(new string[4] { RootDirectory, "Silverlight", "Plugins", EducationRetailFolderName });

	public static string ProjectsDirectory => Path.Combine(new string[4] { RootDirectory, "Resources", "ContentPacks", EducationRetailFolderName });

	public static string InternalProjectsDirectory => Path.Combine(RootDirectory, "Resources", "InternalContentPacks");

	public static string MyBlocksDirectory => Path.Combine(RootDirectory, "Resources", "MyBlocks");

	public static string WebServerDirectory => Path.Combine(RootDirectory, "Resources", "WebContent");

	public static string BuiltinBlockImagesDirectory => Path.Combine(new string[5] { RootDirectory, "Resources", "Blocks", "LEGO", "images" });

	public static string LauncherLocalizationDirectory => Path.Combine(RootDirectory, "Resources", "LauncherLocalization");

	public static string WaitForDebuggerFilePath => Path.Combine(RootDirectory, "WaitForDebugger.rsc");

	public static string EducationFilePath => Path.Combine(new string[4] { RootDirectory, "Resources", "Engine", "education.rsc" });

	public static string DeveloperFilePath => Path.Combine(new string[4] { RootDirectory, "Resources", "Engine", "developer.rsc" });

	public static string SecretImagesFilePath => Path.Combine(new string[4] { RootDirectory, "Resources", "Engine", "engine.rsc" });

	public static string TeacherFilePath => Path.Combine(new string[4] { RootDirectory, "Resources", "Engine", "teacher.rsc" });

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Datalogging", Justification = "No")]
	public static string DataloggingFilePath => Path.Combine(new string[4] { RootDirectory, "Resources", "Engine", "datalogging.rsc" });

	public static string VersionFilePath => Path.Combine(new string[4] { RootDirectory, "Resources", "Engine", "version.rsc" });

	public static string AutoUpdateFilePath => Path.Combine(new string[4] { RootDirectory, "Resources", "Engine", "autoupdate.rsc" });

	public static string FirmwareDirectory => Path.Combine(new string[4] { RootDirectory, "Resources", "Firmware", EducationRetailFolderName });

	public static string DefaultConfigFilePath => Path.Combine(new string[4] { RootDirectory, "Resources", "DefaultConfig", EducationRetailFolderName });

	public static string CachedConfigDirectory => Path.Combine(new string[4]
	{
		Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
		"LEGO",
		"MINDSTORMS EV3",
		"config"
	});

	public static string EducationWebConfigFile => "https://config.api.education.lego.com/v1/ev3_desktop_edu";

	public static string RetailWebConfigFile => "https://config.api.education.lego.com/v1/ev3_desktop_retail";

	public static string MapLanguage(string language)
	{
		return _languageMapping[language];
	}

	public static string AbsolutizePathCore(string path, string rootDirectory, bool educationVersion)
	{
		if (path.StartsWith(RootDirectory, StringComparison.OrdinalIgnoreCase))
		{
			path = path.Replace(RootDirectory, string.Empty).TrimStart(new char[1] { Path.DirectorySeparatorChar });
			path = Path.Combine(rootDirectory, path);
		}
		string newValue = (educationVersion ? EducationFolderName : RetailFolderName);
		if (!string.IsNullOrEmpty(EducationRetailFolderName))
		{
			path = path.Replace(EducationRetailFolderName, newValue);
		}
		return path;
	}
}
