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
internal partial class DesignerPropertiesPage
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
				System.Resources.ResourceManager resourceManager = new System.Resources.ResourceManager("NationalInstruments.SourceModel.Resources.DesignerPropertiesPage", typeof(DesignerPropertiesPage).Assembly);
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

	internal static string HoverSelect => ResourceManager.GetString("HoverSelect", resourceCulture);

	internal static string PaletteIconSize => ResourceManager.GetString("PaletteIconSize", resourceCulture);

	internal static string Selection => ResourceManager.GetString("Selection", resourceCulture);

	internal static string ZoomControl => ResourceManager.GetString("ZoomControl", resourceCulture);

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode")]
	internal DesignerPropertiesPage()
	{
	}

	internal static string _zoomCtrlWheel => ResourceManager.GetString("_zoomCtrlWheel", resourceCulture);

	internal static string _smallPaletteIcons => ResourceManager.GetString("_smallPaletteIcons", resourceCulture);

	internal static string _zoomWheel => ResourceManager.GetString("_zoomWheel", resourceCulture);

	internal static string _largePaletteIcons => ResourceManager.GetString("_largePaletteIcons", resourceCulture);
}
