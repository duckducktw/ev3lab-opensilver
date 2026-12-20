using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace NationalInstruments.X3.Localization;

[DebuggerNonUserCode]
[CompilerGenerated]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
public class GeneralEditor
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
				ResourceManager resourceManager = new ResourceManager("NationalInstruments.X3.Localization.GeneralEditor", typeof(GeneralEditor).Assembly);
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

	public static string AllBrickFilesFilter => ResourceManager.GetString("AllBrickFilesFilter", resourceCulture);

	public static string AllFilesFilter => ResourceManager.GetString("AllFilesFilter", resourceCulture);

	public static string AudioFilesFilter => ResourceManager.GetString("AudioFilesFilter", resourceCulture);

	public static string BooleanFalse => ResourceManager.GetString("BooleanFalse", resourceCulture);

	public static string BooleanTrue => ResourceManager.GetString("BooleanTrue", resourceCulture);

	public static string BrickImageFilesFilter => ResourceManager.GetString("BrickImageFilesFilter", resourceCulture);

	public static string BrickSoundFilesFilter => ResourceManager.GetString("BrickSoundFilesFilter", resourceCulture);

	public static string BrowseButton => ResourceManager.GetString("BrowseButton", resourceCulture);

	public static string CancelButton => ResourceManager.GetString("CancelButton", resourceCulture);

	public static string CloseButton => ResourceManager.GetString("CloseButton", resourceCulture);

	public static string DataLogDataFilesFilter => ResourceManager.GetString("DataLogDataFilesFilter", resourceCulture);

	public static string DataSetExportLogFilesFilter => ResourceManager.GetString("DataSetExportLogFilesFilter", resourceCulture);

	public static string DefaultButton => ResourceManager.GetString("DefaultButton", resourceCulture);

	public static string DefaultProgrammingDocumentName => ResourceManager.GetString("DefaultProgrammingDocumentName", resourceCulture);

	public static string DoneButton => ResourceManager.GetString("DoneButton", resourceCulture);

	public static string DontSaveButton => ResourceManager.GetString("DontSaveButton", resourceCulture);

	public static string ExportButton => ResourceManager.GetString("ExportButton", resourceCulture);

	public static string ExportedBlockFilesFilter => ResourceManager.GetString("ExportedBlockFilesFilter", resourceCulture);

	public static string FinishButton => ResourceManager.GetString("FinishButton", resourceCulture);

	public static string ImageFilesFilter => ResourceManager.GetString("ImageFilesFilter", resourceCulture);

	public static string ImportableFilesFilter => ResourceManager.GetString("ImportableFilesFilter", resourceCulture);

	public static string MaximizeTooltip => ResourceManager.GetString("MaximizeTooltip", resourceCulture);

	public static string MinimizeTooltip => ResourceManager.GetString("MinimizeTooltip", resourceCulture);

	public static string MoreInformationLink => ResourceManager.GetString("MoreInformationLink", resourceCulture);

	public static string NoButton => ResourceManager.GetString("NoButton", resourceCulture);

	public static string OkButton => ResourceManager.GetString("OkButton", resourceCulture);

	public static string OverwriteButton => ResourceManager.GetString("OverwriteButton", resourceCulture);

	public static string RefreshButton => ResourceManager.GetString("RefreshButton", resourceCulture);

	public static string RemoveButton => ResourceManager.GetString("RemoveButton", resourceCulture);

	public static string RetryButton => ResourceManager.GetString("RetryButton", resourceCulture);

	public static string RTFFilesFilter => ResourceManager.GetString("RTFFilesFilter", resourceCulture);

	public static string RXEFilesFilter => ResourceManager.GetString("RXEFilesFilter", resourceCulture);

	public static string SaveButton => ResourceManager.GetString("SaveButton", resourceCulture);

	public static string SingleProjectFilter => ResourceManager.GetString("SingleProjectFilter", resourceCulture);

	public static string SingleSharedFilter => ResourceManager.GetString("SingleSharedFilter", resourceCulture);

	public static string TooltipAddProgram => ResourceManager.GetString("TooltipAddProgram", resourceCulture);

	public static string TooltipAddProgramEdu => ResourceManager.GetString("TooltipAddProgramEdu", resourceCulture);

	public static string TooltipClose => ResourceManager.GetString("TooltipClose", resourceCulture);

	public static string TooltipDisable => ResourceManager.GetString("TooltipDisable", resourceCulture);

	public static string TooltipEnable => ResourceManager.GetString("TooltipEnable", resourceCulture);

	public static string TooltipExperiment => ResourceManager.GetString("TooltipExperiment", resourceCulture);

	public static string TooltipLobby => ResourceManager.GetString("TooltipLobby", resourceCulture);

	public static string TooltipNewProject => ResourceManager.GetString("TooltipNewProject", resourceCulture);

	public static string TooltipProgram => ResourceManager.GetString("TooltipProgram", resourceCulture);

	public static string TooltipProjectProperties => ResourceManager.GetString("TooltipProjectProperties", resourceCulture);

	public static string TooltipRemove => ResourceManager.GetString("TooltipRemove", resourceCulture);

	public static string TooltipSelect => ResourceManager.GetString("TooltipSelect", resourceCulture);

	public static string TooltipUnselect => ResourceManager.GetString("TooltipUnselect", resourceCulture);

	public static string VideoFilesFilter => ResourceManager.GetString("VideoFilesFilter", resourceCulture);

	public static string WindowTitleEducationStudent => ResourceManager.GetString("WindowTitleEducationStudent", resourceCulture);

	public static string WindowTitleEducationTeacher => ResourceManager.GetString("WindowTitleEducationTeacher", resourceCulture);

	public static string WindowTitleRetail => ResourceManager.GetString("WindowTitleRetail", resourceCulture);

	public static string XmlFilesFilter => ResourceManager.GetString("XmlFilesFilter", resourceCulture);

	public static string YesButton => ResourceManager.GetString("YesButton", resourceCulture);

	internal GeneralEditor()
	{
	}
}
