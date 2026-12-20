using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace NationalInstruments.SourceModel.Resources;

[DebuggerNonUserCode]
[CompilerGenerated]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
internal partial class DesignerPaletteHolder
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
				System.Resources.ResourceManager resourceManager = new System.Resources.ResourceManager("NationalInstruments.SourceModel.Resources.DesignerPaletteHolder", typeof(DesignerPaletteHolder).Assembly);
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

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode")]
	internal DesignerPaletteHolder()
	{
	}

	internal static string _noPaletteForDocument => ResourceManager.GetString("_noPaletteForDocument", resourceCulture);

	internal static string _noEditorText => ResourceManager.GetString("_noEditorText", resourceCulture);

	internal static string _noPlacementText => ResourceManager.GetString("_noPlacementText", resourceCulture);

	internal static string _noActiveDocumentText => ResourceManager.GetString("_noActiveDocumentText", resourceCulture);
}
