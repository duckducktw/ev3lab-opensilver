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
internal partial class LoadingDocumentsDialog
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
				ResourceManager resourceManager = new ResourceManager("NationalInstruments.Shell.Resources.LoadingDocumentsDialog", typeof(LoadingDocumentsDialog).Assembly);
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

	internal static string PleaseWait => ResourceManager.GetString("PleaseWait", resourceCulture);

	internal static string PressCancel => ResourceManager.GetString("PressCancel", resourceCulture);

	internal static string RemainingDocuments => ResourceManager.GetString("RemainingDocuments", resourceCulture);

	internal static string Title => ResourceManager.GetString("Title", resourceCulture);

	internal static string UnknownDocuments => ResourceManager.GetString("UnknownDocuments", resourceCulture);

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode")]
	internal LoadingDocumentsDialog()
	{
	}
}
