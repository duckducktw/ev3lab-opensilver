using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace NationalInstruments.SourceModel.Resources;

[CompilerGenerated]
[DebuggerNonUserCode]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
internal class FileStorageManager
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
				System.Resources.ResourceManager resourceManager = new System.Resources.ResourceManager("NationalInstruments.SourceModel.Resources.FileStorageManager", typeof(FileStorageManager).Assembly);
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

	internal static string UntitledDocument => ResourceManager.GetString("UntitledDocument", resourceCulture);

	internal static string UntitledDocumentN_Format => ResourceManager.GetString("UntitledDocumentN_Format", resourceCulture);

	internal static string UntitledDocumentNWithTypeName_Format => ResourceManager.GetString("UntitledDocumentNWithTypeName_Format", resourceCulture);

	internal static string UntitledDocumentWithTypeName_Format => ResourceManager.GetString("UntitledDocumentWithTypeName_Format", resourceCulture);

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode")]
	internal FileStorageManager()
	{
	}
}
