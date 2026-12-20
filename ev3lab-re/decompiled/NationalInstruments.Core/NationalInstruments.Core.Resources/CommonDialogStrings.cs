using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace NationalInstruments.Core.Resources;

[CompilerGenerated]
[DebuggerNonUserCode]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
internal class CommonDialogStrings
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
				ResourceManager resourceManager = new ResourceManager("NationalInstruments.Core.Resources.CommonDialogStrings", typeof(CommonDialogStrings).Assembly);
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

	internal static string Abort => ResourceManager.GetString("Abort", resourceCulture);

	internal static string Cancel => ResourceManager.GetString("Cancel", resourceCulture);

	internal static string Continue => ResourceManager.GetString("Continue", resourceCulture);

	internal static string OK => ResourceManager.GetString("OK", resourceCulture);

	internal static string Save => ResourceManager.GetString("Save", resourceCulture);

	internal CommonDialogStrings()
	{
	}
}
