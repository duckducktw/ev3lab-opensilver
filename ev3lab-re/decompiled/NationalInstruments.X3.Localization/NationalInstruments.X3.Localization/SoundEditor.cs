using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace NationalInstruments.X3.Localization;

[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
[CompilerGenerated]
[DebuggerNonUserCode]
public class SoundEditor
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
				ResourceManager resourceManager = new ResourceManager("NationalInstruments.X3.Localization.SoundEditor", typeof(SoundEditor).Assembly);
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

	public static string AudioFilesFilter => ResourceManager.GetString("AudioFilesFilter", resourceCulture);

	public static string ButtonClose => ResourceManager.GetString("ButtonClose", resourceCulture);

	public static string ButtonOpen => ResourceManager.GetString("ButtonOpen", resourceCulture);

	public static string ButtonSave => ResourceManager.GetString("ButtonSave", resourceCulture);

	public static string ButtonSaveWarnCancel => ResourceManager.GetString("ButtonSaveWarnCancel", resourceCulture);

	public static string ButtonSaveWarnDontSave => ResourceManager.GetString("ButtonSaveWarnDontSave", resourceCulture);

	public static string ButtonSaveWarnSave => ResourceManager.GetString("ButtonSaveWarnSave", resourceCulture);

	public static string ConfirmFileOverwriteDialogCancel => ResourceManager.GetString("ConfirmFileOverwriteDialogCancel", resourceCulture);

	public static string ConfirmFileOverwriteDialogOk => ResourceManager.GetString("ConfirmFileOverwriteDialogOk", resourceCulture);

	public static string ConfirmFileOverwriteDialogPrompt => ResourceManager.GetString("ConfirmFileOverwriteDialogPrompt", resourceCulture);

	public static string ConfirmFileOverwriteDialogTitle => ResourceManager.GetString("ConfirmFileOverwriteDialogTitle", resourceCulture);

	public static string SaveDialogCancel => ResourceManager.GetString("SaveDialogCancel", resourceCulture);

	public static string SaveDialogOk => ResourceManager.GetString("SaveDialogOk", resourceCulture);

	public static string SaveDialogPrompt => ResourceManager.GetString("SaveDialogPrompt", resourceCulture);

	public static string SaveDialogTitle => ResourceManager.GetString("SaveDialogTitle", resourceCulture);

	public static string SaveWarn => ResourceManager.GetString("SaveWarn", resourceCulture);

	public static string SoundEditorHeader => ResourceManager.GetString("SoundEditorHeader", resourceCulture);

	public static string StatusReady => ResourceManager.GetString("StatusReady", resourceCulture);

	public static string StatusRecorded => ResourceManager.GetString("StatusRecorded", resourceCulture);

	public static string StatusRecording => ResourceManager.GetString("StatusRecording", resourceCulture);

	public static string StringValidationFileName => ResourceManager.GetString("StringValidationFileName", resourceCulture);

	public static string TooltipPlay => ResourceManager.GetString("TooltipPlay", resourceCulture);

	public static string TooltipRecord => ResourceManager.GetString("TooltipRecord", resourceCulture);

	public static string TooltipStop => ResourceManager.GetString("TooltipStop", resourceCulture);

	public static string TooltipTime => ResourceManager.GetString("TooltipTime", resourceCulture);

	public static string TooltipVolume => ResourceManager.GetString("TooltipVolume", resourceCulture);

	public static string TooltipZoomIn => ResourceManager.GetString("TooltipZoomIn", resourceCulture);

	public static string TooltipZoomOut => ResourceManager.GetString("TooltipZoomOut", resourceCulture);

	internal SoundEditor()
	{
	}
}
