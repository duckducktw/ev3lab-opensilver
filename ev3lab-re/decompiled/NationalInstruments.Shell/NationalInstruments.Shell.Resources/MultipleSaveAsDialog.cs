using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace NationalInstruments.Shell.Resources;

[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
[DebuggerNonUserCode]
[CompilerGenerated]
internal partial class MultipleSaveAsDialog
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
				ResourceManager resourceManager = new ResourceManager("NationalInstruments.Shell.Resources.MultipleSaveAsDialog", typeof(MultipleSaveAsDialog).Assembly);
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

	internal static string ConfirmOverwriteMessage => ResourceManager.GetString("ConfirmOverwriteMessage", resourceCulture);

	internal static string ConfirmSaveAsTitle => ResourceManager.GetString("ConfirmSaveAsTitle", resourceCulture);

	internal static string Error_CannotChangeStorageTypes => ResourceManager.GetString("Error_CannotChangeStorageTypes", resourceCulture);

	internal static string Error_DuplicateName => ResourceManager.GetString("Error_DuplicateName", resourceCulture);

	internal static string Error_InvalidName => ResourceManager.GetString("Error_InvalidName", resourceCulture);

	internal static string Error_MustSaveInMyDocuments => ResourceManager.GetString("Error_MustSaveInMyDocuments", resourceCulture);

	internal static string Error_NameTooLong => ResourceManager.GetString("Error_NameTooLong", resourceCulture);

	internal static string Filename => ResourceManager.GetString("Filename", resourceCulture);

	internal static string Location => ResourceManager.GetString("Location", resourceCulture);

	internal static string Project => ResourceManager.GetString("Project", resourceCulture);

	internal static string ProjectLocation => ResourceManager.GetString("ProjectLocation", resourceCulture);

	internal static string ProjectName => ResourceManager.GetString("ProjectName", resourceCulture);

	internal static string Title => ResourceManager.GetString("Title", resourceCulture);

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode")]
	internal MultipleSaveAsDialog()
	{
	}
}
