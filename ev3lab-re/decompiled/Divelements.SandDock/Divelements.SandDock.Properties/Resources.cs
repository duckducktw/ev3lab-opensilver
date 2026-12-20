using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Divelements.SandDock.Properties;

[CompilerGenerated]
[DebuggerNonUserCode]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
internal class Resources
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
				ResourceManager resourceManager = new ResourceManager("Divelements.SandDock.Properties.Resources", typeof(Resources).Assembly);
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

	internal static string ExceptionAlreadyParented => ResourceManager.GetString("ExceptionAlreadyParented", resourceCulture);

	internal static string ExceptionCannotRemoveDockableWindow => ResourceManager.GetString("ExceptionCannotRemoveDockableWindow", resourceCulture);

	internal static string ExceptionCannotRemoveWindowGroup => ResourceManager.GetString("ExceptionCannotRemoveWindowGroup", resourceCulture);

	internal static string ExceptionDefaultWindowHost => ResourceManager.GetString("ExceptionDefaultWindowHost", resourceCulture);

	internal static string ExceptionDockSiteContent => ResourceManager.GetString("ExceptionDockSiteContent", resourceCulture);

	internal static string ExceptionDockSiteRequired => ResourceManager.GetString("ExceptionDockSiteRequired", resourceCulture);

	internal static string ExceptionDocumentContainerRequired => ResourceManager.GetString("ExceptionDocumentContainerRequired", resourceCulture);

	internal static string ExceptionLayoutLocked => ResourceManager.GetString("ExceptionLayoutLocked", resourceCulture);

	internal static string ExceptionModalContext => ResourceManager.GetString("ExceptionModalContext", resourceCulture);

	internal static string ExceptionNoParentWindowHost => ResourceManager.GetString("ExceptionNoParentWindowHost", resourceCulture);

	internal static string ExceptionNotReentrant => ResourceManager.GetString("ExceptionNotReentrant", resourceCulture);

	internal static string ExceptionOnlyDockableWindowsAllowed => ResourceManager.GetString("ExceptionOnlyDockableWindowsAllowed", resourceCulture);

	internal static string ExceptionOnlyOneAdditionSupported => ResourceManager.GetString("ExceptionOnlyOneAdditionSupported", resourceCulture);

	internal static string ExceptionWindowNotOpen => ResourceManager.GetString("ExceptionWindowNotOpen", resourceCulture);

	internal Resources()
	{
	}
}
