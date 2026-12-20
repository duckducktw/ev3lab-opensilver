using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace NationalInstruments.SourceModel.Resources;

[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
[DebuggerNonUserCode]
[CompilerGenerated]
internal class ExceptionStrings
{
	private static System.Resources.ResourceManager resourceMan;

	private static CultureInfo resourceCulture;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static System.Resources.ResourceManager ResourceManager
	{
		get
		{
			if (object.ReferenceEquals(resourceMan, null))
			{
				System.Resources.ResourceManager resourceManager = new System.Resources.ResourceManager("NationalInstruments.SourceModel.Resources.ExceptionStrings", typeof(ExceptionStrings).Assembly);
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

	internal static string EmptyNamespace => ResourceManager.GetString("EmptyNamespace", resourceCulture);

	internal static string EmptySourceFile => ResourceManager.GetString("EmptySourceFile", resourceCulture);

	internal static string EmptySourceFragment => ResourceManager.GetString("EmptySourceFragment", resourceCulture);

	internal static string ExpectedSourceFragmentElement => ResourceManager.GetString("ExpectedSourceFragmentElement", resourceCulture);

	internal static string InvalidSourceFile => ResourceManager.GetString("InvalidSourceFile", resourceCulture);

	internal static string InvalidSourceFragment => ResourceManager.GetString("InvalidSourceFragment", resourceCulture);

	internal static string InvalidUsingContent => ResourceManager.GetString("InvalidUsingContent", resourceCulture);

	internal static string NoParser => ResourceManager.GetString("NoParser", resourceCulture);

	internal static string RootNotSourceFile => ResourceManager.GetString("RootNotSourceFile", resourceCulture);

	internal static string UnknownContent => ResourceManager.GetString("UnknownContent", resourceCulture);

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode")]
	internal ExceptionStrings()
	{
	}
}
