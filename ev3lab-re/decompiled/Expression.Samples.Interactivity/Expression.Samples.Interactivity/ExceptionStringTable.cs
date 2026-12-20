using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Expression.Samples.Interactivity;

[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
[DebuggerNonUserCode]
[CompilerGenerated]
public class ExceptionStringTable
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
				ResourceManager resourceManager = new ResourceManager("Expression.Samples.Interactivity.ExceptionStringTable", typeof(ExceptionStringTable).Assembly);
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

	public static string CallMethodActionMethodDoesNotExistMessage => ResourceManager.GetString("CallMethodActionMethodDoesNotExistMessage", resourceCulture);

	public static string CallMethodActionZeroParametersOnlyMessage => ResourceManager.GetString("CallMethodActionZeroParametersOnlyMessage", resourceCulture);

	public static string UnableToResolveTargetNameWarningMessage => ResourceManager.GetString("UnableToResolveTargetNameWarningMessage", resourceCulture);

	internal ExceptionStringTable()
	{
	}
}
