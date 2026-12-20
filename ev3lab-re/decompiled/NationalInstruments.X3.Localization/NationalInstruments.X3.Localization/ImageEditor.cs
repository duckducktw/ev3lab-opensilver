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
public class ImageEditor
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
				ResourceManager resourceManager = new ResourceManager("NationalInstruments.X3.Localization.ImageEditor", typeof(ImageEditor).Assembly);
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

	public static string ButtonCancel => ResourceManager.GetString("ButtonCancel", resourceCulture);

	public static string ButtonClose => ResourceManager.GetString("ButtonClose", resourceCulture);

	public static string ButtonNext => ResourceManager.GetString("ButtonNext", resourceCulture);

	public static string ButtonSaveWarnCancel => ResourceManager.GetString("ButtonSaveWarnCancel", resourceCulture);

	public static string ButtonSaveWarnDontSave => ResourceManager.GetString("ButtonSaveWarnDontSave", resourceCulture);

	public static string ButtonSaveWarnSave => ResourceManager.GetString("ButtonSaveWarnSave", resourceCulture);

	public static string ConfirmFileOverwriteDialogCancel => ResourceManager.GetString("ConfirmFileOverwriteDialogCancel", resourceCulture);

	public static string ConfirmFileOverwriteDialogOk => ResourceManager.GetString("ConfirmFileOverwriteDialogOk", resourceCulture);

	public static string ConfirmFileOverwriteDialogPrompt => ResourceManager.GetString("ConfirmFileOverwriteDialogPrompt", resourceCulture);

	public static string ConfirmFileOverwriteDialogTitle => ResourceManager.GetString("ConfirmFileOverwriteDialogTitle", resourceCulture);

	public static string ContrastExplanation => ResourceManager.GetString("ContrastExplanation", resourceCulture);

	public static string ImageEditorHeader => ResourceManager.GetString("ImageEditorHeader", resourceCulture);

	public static string ImageFilesFilter => ResourceManager.GetString("ImageFilesFilter", resourceCulture);

	public static string LargePenLabel => ResourceManager.GetString("LargePenLabel", resourceCulture);

	public static string MediumPenLabel => ResourceManager.GetString("MediumPenLabel", resourceCulture);

	public static string PreviewEV3Header => ResourceManager.GetString("PreviewEV3Header", resourceCulture);

	public static string PreviewExplanation => ResourceManager.GetString("PreviewExplanation", resourceCulture);

	public static string ResizeExplanation => ResourceManager.GetString("ResizeExplanation", resourceCulture);

	public static string SaveDialogCancel => ResourceManager.GetString("SaveDialogCancel", resourceCulture);

	public static string SaveDialogOk => ResourceManager.GetString("SaveDialogOk", resourceCulture);

	public static string SaveDialogPrompt => ResourceManager.GetString("SaveDialogPrompt", resourceCulture);

	public static string SaveDialogTitle => ResourceManager.GetString("SaveDialogTitle", resourceCulture);

	public static string SaveWarn => ResourceManager.GetString("SaveWarn", resourceCulture);

	public static string SmallPenLabel => ResourceManager.GetString("SmallPenLabel", resourceCulture);

	public static string StringValidationFileName => ResourceManager.GetString("StringValidationFileName", resourceCulture);

	public static string TextStyleLabel => ResourceManager.GetString("TextStyleLabel", resourceCulture);

	public static string TooltipContrast => ResourceManager.GetString("TooltipContrast", resourceCulture);

	public static string TooltipCopy => ResourceManager.GetString("TooltipCopy", resourceCulture);

	public static string TooltipCut => ResourceManager.GetString("TooltipCut", resourceCulture);

	public static string TooltipEllipse => ResourceManager.GetString("TooltipEllipse", resourceCulture);

	public static string TooltipErase => ResourceManager.GetString("TooltipErase", resourceCulture);

	public static string TooltipFill => ResourceManager.GetString("TooltipFill", resourceCulture);

	public static string TooltipLine => ResourceManager.GetString("TooltipLine", resourceCulture);

	public static string TooltipNew => ResourceManager.GetString("TooltipNew", resourceCulture);

	public static string TooltipOpen => ResourceManager.GetString("TooltipOpen", resourceCulture);

	public static string TooltipPaste => ResourceManager.GetString("TooltipPaste", resourceCulture);

	public static string TooltipPencil => ResourceManager.GetString("TooltipPencil", resourceCulture);

	public static string TooltipRectangle => ResourceManager.GetString("TooltipRectangle", resourceCulture);

	public static string TooltipRedo => ResourceManager.GetString("TooltipRedo", resourceCulture);

	public static string TooltipSave => ResourceManager.GetString("TooltipSave", resourceCulture);

	public static string TooltipSelect => ResourceManager.GetString("TooltipSelect", resourceCulture);

	public static string TooltipText => ResourceManager.GetString("TooltipText", resourceCulture);

	public static string TooltipUndo => ResourceManager.GetString("TooltipUndo", resourceCulture);

	public static string TooltipZoomIn => ResourceManager.GetString("TooltipZoomIn", resourceCulture);

	public static string TooltipZoomOut => ResourceManager.GetString("TooltipZoomOut", resourceCulture);

	internal ImageEditor()
	{
	}
}
