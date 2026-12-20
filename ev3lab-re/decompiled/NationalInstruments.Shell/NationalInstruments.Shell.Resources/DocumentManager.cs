using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace NationalInstruments.Shell.Resources;

[DebuggerNonUserCode]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
[CompilerGenerated]
internal class DocumentManager
{
	private static ResourceManager resourceMan;

	private static CultureInfo resourceCulture;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static ResourceManager ResourceManager
	{
		get
		{
			if (object.ReferenceEquals(resourceMan, null))
			{
				ResourceManager resourceManager = new ResourceManager("NationalInstruments.Shell.Resources.DocumentManager", typeof(DocumentManager).Assembly);
				resourceMan = resourceManager;
			}
			return resourceMan;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static CultureInfo Culture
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

	internal static string DeletePromptMultipleFormat => ResourceManager.GetString("DeletePromptMultipleFormat", resourceCulture);

	internal static string DeletePromptOneFormat => ResourceManager.GetString("DeletePromptOneFormat", resourceCulture);

	internal static string DeletePromptTitle => ResourceManager.GetString("DeletePromptTitle", resourceCulture);

	internal static string Error_CannotLoadFromZIP => ResourceManager.GetString("Error_CannotLoadFromZIP", resourceCulture);

	internal static string Error_DeleteFailedMessage => ResourceManager.GetString("Error_DeleteFailedMessage", resourceCulture);

	internal static string Error_DeleteFailedTitle => ResourceManager.GetString("Error_DeleteFailedTitle", resourceCulture);

	internal static string Error_FileAlreadyInProject => ResourceManager.GetString("Error_FileAlreadyInProject", resourceCulture);

	internal static string Error_ImportProjectFailedTitle => ResourceManager.GetString("Error_ImportProjectFailedTitle", resourceCulture);

	internal static string Error_InvalidProjectZIP => ResourceManager.GetString("Error_InvalidProjectZIP", resourceCulture);

	internal static string Error_InvalidZIP => ResourceManager.GetString("Error_InvalidZIP", resourceCulture);

	internal static string Error_LoadErrorTitle => ResourceManager.GetString("Error_LoadErrorTitle", resourceCulture);

	internal static string Error_NoDocumentMatchesName => ResourceManager.GetString("Error_NoDocumentMatchesName", resourceCulture);

	internal static string Error_NoProjectStorageTypes => ResourceManager.GetString("Error_NoProjectStorageTypes", resourceCulture);

	internal static string Error_OpenFailedTitle => ResourceManager.GetString("Error_OpenFailedTitle", resourceCulture);

	internal static string Error_SaveErrorTitle => ResourceManager.GetString("Error_SaveErrorTitle", resourceCulture);

	internal static string Error_UnknownProblem => ResourceManager.GetString("Error_UnknownProblem", resourceCulture);

	internal static string Error_UnknownProblemLoadingFormat => ResourceManager.GetString("Error_UnknownProblemLoadingFormat", resourceCulture);

	internal static string Error_UnsupportedFileType => ResourceManager.GetString("Error_UnsupportedFileType", resourceCulture);

	internal static string NewDocumentFormat => ResourceManager.GetString("NewDocumentFormat", resourceCulture);

	internal static string OpenPrompt => ResourceManager.GetString("OpenPrompt", resourceCulture);

	internal static string ProjectOpenPrompt => ResourceManager.GetString("ProjectOpenPrompt", resourceCulture);

	internal static string SavePrompMessagetFormat => ResourceManager.GetString("SavePrompMessagetFormat", resourceCulture);

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode")]
	internal DocumentManager()
	{
	}
}
