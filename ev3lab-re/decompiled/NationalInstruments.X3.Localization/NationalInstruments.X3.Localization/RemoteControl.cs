using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace NationalInstruments.X3.Localization;

[CompilerGenerated]
[DebuggerNonUserCode]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
public class RemoteControl
{
	private static ResourceManager resourceMan;

	private static CultureInfo resourceCulture;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static ResourceManager ResourceManager
	{
		get
		{
			if (object.ReferenceEquals(resourceMan, null))
			{
				ResourceManager resourceManager = new ResourceManager("NationalInstruments.X3.Localization.RemoteControl", typeof(RemoteControl).Assembly);
				resourceMan = resourceManager;
			}
			return resourceMan;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static CultureInfo Culture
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

	public static string RemoteControlHeader => ResourceManager.GetString("RemoteControlHeader", resourceCulture);

	public static string TooltipInvert => ResourceManager.GetString("TooltipInvert", resourceCulture);

	public static string TooltipPort => ResourceManager.GetString("TooltipPort", resourceCulture);

	public static string TooltipPowerLevel => ResourceManager.GetString("TooltipPowerLevel", resourceCulture);

	internal RemoteControl()
	{
	}
}
