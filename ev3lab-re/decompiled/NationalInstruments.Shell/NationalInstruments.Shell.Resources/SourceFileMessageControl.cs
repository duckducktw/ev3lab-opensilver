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
internal partial class SourceFileMessageControl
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
				ResourceManager resourceManager = new ResourceManager("NationalInstruments.Shell.Resources.SourceFileMessageControl", typeof(SourceFileMessageControl).Assembly);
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

	internal static string Message => ResourceManager.GetString("Message", resourceCulture);

	internal static string Severity => ResourceManager.GetString("Severity", resourceCulture);


	internal static string ShowNode => ResourceManager.GetString("ShowNode", resourceCulture);

	internal static string Source => ResourceManager.GetString("Source", resourceCulture);

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode")]
	internal SourceFileMessageControl()
	{
	}

	internal static string showErrorFlags => ResourceManager.GetString("showErrorFlags", resourceCulture);
}
