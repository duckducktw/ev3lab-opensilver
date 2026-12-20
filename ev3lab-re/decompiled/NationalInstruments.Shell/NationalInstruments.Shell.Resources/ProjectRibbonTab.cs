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
internal partial class ProjectRibbonTab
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
				ResourceManager resourceManager = new ResourceManager("NationalInstruments.Shell.Resources.ProjectRibbonTab", typeof(ProjectRibbonTab).Assembly);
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

	internal static string BuildGroup => ResourceManager.GetString("BuildGroup", resourceCulture);

	internal static string BuildItem_Application => ResourceManager.GetString("BuildItem_Application", resourceCulture);

	internal static string BuildItem_Library => ResourceManager.GetString("BuildItem_Library", resourceCulture);

	internal static string BuildItem_SourceDistribution => ResourceManager.GetString("BuildItem_SourceDistribution", resourceCulture);

	internal static string DisplayName => ResourceManager.GetString("DisplayName", resourceCulture);

	internal static string FilesGroup => ResourceManager.GetString("FilesGroup", resourceCulture);

	internal static string ProjectGroup => ResourceManager.GetString("ProjectGroup", resourceCulture);

	internal static string ReferencesGroup => ResourceManager.GetString("ReferencesGroup", resourceCulture);

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode")]
	internal ProjectRibbonTab()
	{
	}
}
