using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace NationalInstruments.Shell.Resources;

[DebuggerNonUserCode]
[CompilerGenerated]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
internal partial class AppErrorReportDialog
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
				ResourceManager resourceManager = new ResourceManager("NationalInstruments.Shell.Resources.AppErrorReportDialog", typeof(AppErrorReportDialog).Assembly);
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



	internal static string _showDetails_HideDetails => ResourceManager.GetString("_showDetails_HideDetails", resourceCulture);

	internal static string _showDetails_ShowDetails => ResourceManager.GetString("_showDetails_ShowDetails", resourceCulture);

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode")]
	internal AppErrorReportDialog()
	{
	}

	internal static string _CopyButton => ResourceManager.GetString("_CopyButton", resourceCulture);

	internal static string _CloseButton => ResourceManager.GetString("_CloseButton", resourceCulture);
}
