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
internal partial class ViewRibbonTab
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
				ResourceManager resourceManager = new ResourceManager("NationalInstruments.Shell.Resources.ViewRibbonTab", typeof(ViewRibbonTab).Assembly);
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

	internal static string DisplayName => ResourceManager.GetString("DisplayName", resourceCulture);

	internal static string Panes => ResourceManager.GetString("Panes", resourceCulture);

	internal static string ShowHide => ResourceManager.GetString("ShowHide", resourceCulture);

	internal static string Switch => ResourceManager.GetString("Switch", resourceCulture);

	internal static string Window => ResourceManager.GetString("Window", resourceCulture);

	internal static string Workspace => ResourceManager.GetString("Workspace", resourceCulture);

	internal static string Zoom => ResourceManager.GetString("Zoom", resourceCulture);

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode")]
	internal ViewRibbonTab()
	{
	}
}
