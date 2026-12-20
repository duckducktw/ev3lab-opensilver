using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace NationalInstruments.ProjectExplorer.Resources;

[CompilerGenerated]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
[DebuggerNonUserCode]
internal class ProjectExplorerCommands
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
				ResourceManager resourceManager = new ResourceManager("NationalInstruments.ProjectExplorer.Resources.ProjectExplorerCommands", typeof(ProjectExplorerCommands).Assembly);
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

	internal static string AddExistingItemCommand => ResourceManager.GetString("AddExistingItemCommand", resourceCulture);

	internal static string Copy => ResourceManager.GetString("Copy", resourceCulture);

	internal static string Cut => ResourceManager.GetString("Cut", resourceCulture);

	internal static string Delete => ResourceManager.GetString("Delete", resourceCulture);

	internal static string Edit => ResourceManager.GetString("Edit", resourceCulture);

	internal static string NewFolderCommand => ResourceManager.GetString("NewFolderCommand", resourceCulture);

	internal static string Paste => ResourceManager.GetString("Paste", resourceCulture);

	internal static string RemoveFromProject => ResourceManager.GetString("RemoveFromProject", resourceCulture);

	internal static string RenameItemCommand => ResourceManager.GetString("RenameItemCommand", resourceCulture);

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode")]
	internal ProjectExplorerCommands()
	{
	}
}
