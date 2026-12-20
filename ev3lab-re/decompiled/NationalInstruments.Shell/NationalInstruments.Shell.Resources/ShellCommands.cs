using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace NationalInstruments.Shell.Resources;

[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
[CompilerGenerated]
[DebuggerNonUserCode]
internal class ShellCommands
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
				ResourceManager resourceManager = new ResourceManager("NationalInstruments.Shell.Resources.ShellCommands", typeof(ShellCommands).Assembly);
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

	internal static string AddProjectReference => ResourceManager.GetString("AddProjectReference", resourceCulture);

	internal static string BuildAndDeploy => ResourceManager.GetString("BuildAndDeploy", resourceCulture);

	internal static string Close => ResourceManager.GetString("Close", resourceCulture);

	internal static string CloseAll => ResourceManager.GetString("CloseAll", resourceCulture);

	internal static string CloseAllButCurrent => ResourceManager.GetString("CloseAllButCurrent", resourceCulture);

	internal static string DocumentOpen => ResourceManager.GetString("DocumentOpen", resourceCulture);

	internal static string DocumentRun => ResourceManager.GetString("DocumentRun", resourceCulture);

	internal static string DocumentSave => ResourceManager.GetString("DocumentSave", resourceCulture);

	internal static string EditRedo => ResourceManager.GetString("EditRedo", resourceCulture);

	internal static string EditUndo => ResourceManager.GetString("EditUndo", resourceCulture);

	internal static string Exit => ResourceManager.GetString("Exit", resourceCulture);

	internal static string Float => ResourceManager.GetString("Float", resourceCulture);

	internal static string FullScreen => ResourceManager.GetString("FullScreen", resourceCulture);

	internal static string Help => ResourceManager.GetString("Help", resourceCulture);

	internal static string ImportDocument => ResourceManager.GetString("ImportDocument", resourceCulture);

	internal static string New => ResourceManager.GetString("New", resourceCulture);

	internal static string Open => ResourceManager.GetString("Open", resourceCulture);

	internal static string Options => ResourceManager.GetString("Options", resourceCulture);

	internal static string ProjectClose => ResourceManager.GetString("ProjectClose", resourceCulture);

	internal static string ProjectExport => ResourceManager.GetString("ProjectExport", resourceCulture);

	internal static string ProjectImportFromZip => ResourceManager.GetString("ProjectImportFromZip", resourceCulture);

	internal static string ProjectNew => ResourceManager.GetString("ProjectNew", resourceCulture);

	internal static string ProjectOpen => ResourceManager.GetString("ProjectOpen", resourceCulture);

	internal static string ProjectSave => ResourceManager.GetString("ProjectSave", resourceCulture);

	internal static string ProjectSaveAs => ResourceManager.GetString("ProjectSaveAs", resourceCulture);

	internal static string ProjectSaveItems => ResourceManager.GetString("ProjectSaveItems", resourceCulture);

	internal static string ProjectShare => ResourceManager.GetString("ProjectShare", resourceCulture);

	internal static string ProjectsManage => ResourceManager.GetString("ProjectsManage", resourceCulture);

	internal static string ResetWorkspace => ResourceManager.GetString("ResetWorkspace", resourceCulture);

	internal static string SaveAll => ResourceManager.GetString("SaveAll", resourceCulture);

	internal static string Split => ResourceManager.GetString("Split", resourceCulture);

	internal static string SwitchTo => ResourceManager.GetString("SwitchTo", resourceCulture);

	internal static string ViewReleases => ResourceManager.GetString("ViewReleases", resourceCulture);

	internal static string ZoomIn => ResourceManager.GetString("ZoomIn", resourceCulture);

	internal static string ZoomOut => ResourceManager.GetString("ZoomOut", resourceCulture);

	internal static string ZoomToFit => ResourceManager.GetString("ZoomToFit", resourceCulture);

	internal static string ZoomToFit_Help => ResourceManager.GetString("ZoomToFit_Help", resourceCulture);

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode")]
	internal ShellCommands()
	{
	}
}
