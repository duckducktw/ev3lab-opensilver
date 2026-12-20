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
internal class DebugSupport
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
				ResourceManager resourceManager = new ResourceManager("NationalInstruments.Core.Resources.DebugSupport", typeof(DebugSupport).Assembly);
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

	internal static string AnInternalErrorOccurred => ResourceManager.GetString("AnInternalErrorOccurred", resourceCulture);

	internal static string AnUnexpectedErrorOccurred => ResourceManager.GetString("AnUnexpectedErrorOccurred", resourceCulture);

	internal static string ContactNationalInstruments => ResourceManager.GetString("ContactNationalInstruments", resourceCulture);

	internal static string DebugAssertionFailed => ResourceManager.GetString("DebugAssertionFailed", resourceCulture);

	internal static string ErrorMessageFormat => ResourceManager.GetString("ErrorMessageFormat", resourceCulture);

	internal static string InternalError => ResourceManager.GetString("InternalError", resourceCulture);

	internal static string UnexpectedError => ResourceManager.GetString("UnexpectedError", resourceCulture);

	internal static string Unknown => ResourceManager.GetString("Unknown", resourceCulture);

	internal DebugSupport()
	{
	}
}
