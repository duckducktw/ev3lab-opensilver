using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace NationalInstruments.X3.Localization;

[CompilerGenerated]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
[DebuggerNonUserCode]
public class MenuStrings
{
	private static ResourceManager resourceMan;

	private static CultureInfo resourceCulture;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static ResourceManager ResourceManager
	{
		get
		{
			if (object.ReferenceEquals(resourceMan, null))
			{
				ResourceManager resourceManager = new ResourceManager("NationalInstruments.X3.Localization.MenuStrings", typeof(MenuStrings).Assembly);
				resourceMan = resourceManager;
			}
			return resourceMan;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static CultureInfo Culture
	{
		get
		{
			return resourceCulture;
		}
		set
		{
			resourceCulture = value;
		}
	}

	public static string CloseDocument => ResourceManager.GetString("CloseDocument", resourceCulture);

	public static string EditCopy => ResourceManager.GetString("EditCopy", resourceCulture);

	public static string EditCut => ResourceManager.GetString("EditCut", resourceCulture);

	public static string EditLanguages => ResourceManager.GetString("EditLanguages", resourceCulture);

	public static string EditPaste => ResourceManager.GetString("EditPaste", resourceCulture);

	public static string EditRedo => ResourceManager.GetString("EditRedo", resourceCulture);

	public static string EditUndo => ResourceManager.GetString("EditUndo", resourceCulture);

	public static string FileCloseProject => ResourceManager.GetString("FileCloseProject", resourceCulture);

	public static string FileExit => ResourceManager.GetString("FileExit", resourceCulture);

	public static string FileNewExperiment => ResourceManager.GetString("FileNewExperiment", resourceCulture);

	public static string FileNewExperimentProject => ResourceManager.GetString("FileNewExperimentProject", resourceCulture);

	public static string FileNewProgram => ResourceManager.GetString("FileNewProgram", resourceCulture);

	public static string FileNewProgrammingProject => ResourceManager.GetString("FileNewProgrammingProject", resourceCulture);

	public static string FileNewProject => ResourceManager.GetString("FileNewProject", resourceCulture);

	public static string FileOpenProject => ResourceManager.GetString("FileOpenProject", resourceCulture);

	public static string FilePrint => ResourceManager.GetString("FilePrint", resourceCulture);

	public static string FileSaveProject => ResourceManager.GetString("FileSaveProject", resourceCulture);

	public static string FileSaveProjectAs => ResourceManager.GetString("FileSaveProjectAs", resourceCulture);

	public static string HeaderEdit => ResourceManager.GetString("HeaderEdit", resourceCulture);

	public static string HeaderFile => ResourceManager.GetString("HeaderFile", resourceCulture);

	public static string HeaderHelp => ResourceManager.GetString("HeaderHelp", resourceCulture);

	public static string HeaderTools => ResourceManager.GetString("HeaderTools", resourceCulture);

	public static string HelpAbout => ResourceManager.GetString("HelpAbout", resourceCulture);

	public static string HelpContents => ResourceManager.GetString("HelpContents", resourceCulture);

	public static string HelpGiveFeedback => ResourceManager.GetString("HelpGiveFeedback", resourceCulture);

	public static string HelpShowContextHelp => ResourceManager.GetString("HelpShowContextHelp", resourceCulture);

	public static string HelpShowOverlayHelp => ResourceManager.GetString("HelpShowOverlayHelp", resourceCulture);

	public static string HelpShowUserGuide => ResourceManager.GetString("HelpShowUserGuide", resourceCulture);

	public static string HelpSoftwareUpdate => ResourceManager.GetString("HelpSoftwareUpdate", resourceCulture);

	public static string HelpSupport => ResourceManager.GetString("HelpSupport", resourceCulture);

	public static string ToolsBlockImportExportWizard => ResourceManager.GetString("ToolsBlockImportExportWizard", resourceCulture);

	public static string ToolsCalibrateSensors => ResourceManager.GetString("ToolsCalibrateSensors", resourceCulture);

	public static string ToolsCreateDataLoggingProgram => ResourceManager.GetString("ToolsCreateDataLoggingProgram", resourceCulture);

	public static string ToolsDataLogFileManager => ResourceManager.GetString("ToolsDataLogFileManager", resourceCulture);

	public static string ToolsDownloadAsApp => ResourceManager.GetString("ToolsDownloadAsApp", resourceCulture);

	public static string ToolsEditDatasets => ResourceManager.GetString("ToolsEditDatasets", resourceCulture);

	public static string ToolsFirmwareUpdate => ResourceManager.GetString("ToolsFirmwareUpdate", resourceCulture);

	public static string ToolsImageEditor => ResourceManager.GetString("ToolsImageEditor", resourceCulture);

	public static string ToolsImportOnBrickProgram => ResourceManager.GetString("ToolsImportOnBrickProgram", resourceCulture);

	public static string ToolsMemoryBrowser => ResourceManager.GetString("ToolsMemoryBrowser", resourceCulture);

	public static string ToolsMyBlockBuilder => ResourceManager.GetString("ToolsMyBlockBuilder", resourceCulture);

	public static string ToolsPresentPortView => ResourceManager.GetString("ToolsPresentPortView", resourceCulture);

	public static string ToolsRemoteControl => ResourceManager.GetString("ToolsRemoteControl", resourceCulture);

	public static string ToolsRemoveValuesFromDataset => ResourceManager.GetString("ToolsRemoveValuesFromDataset", resourceCulture);

	public static string ToolsSoundEditor => ResourceManager.GetString("ToolsSoundEditor", resourceCulture);

	public static string ToolsViewGraphDuringDataLogging => ResourceManager.GetString("ToolsViewGraphDuringDataLogging", resourceCulture);

	public static string ToolsWirelessSetup => ResourceManager.GetString("ToolsWirelessSetup", resourceCulture);

	internal MenuStrings()
	{
	}
}
