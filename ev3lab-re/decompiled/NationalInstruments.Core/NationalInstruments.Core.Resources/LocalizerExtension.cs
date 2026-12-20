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
internal class LocalizerExtension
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
				ResourceManager resourceManager = new ResourceManager("NationalInstruments.Core.Resources.LocalizerExtension", typeof(LocalizerExtension).Assembly);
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

	internal static string MissingKey => ResourceManager.GetString("MissingKey", resourceCulture);

	internal static string MissingString => ResourceManager.GetString("MissingString", resourceCulture);

	internal static string NoRootObjectType => ResourceManager.GetString("NoRootObjectType", resourceCulture);

	internal static string NoValueTarget => ResourceManager.GetString("NoValueTarget", resourceCulture);

	internal LocalizerExtension()
	{
	}
}
