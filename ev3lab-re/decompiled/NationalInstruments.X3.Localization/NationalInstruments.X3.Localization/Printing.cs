using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace NationalInstruments.X3.Localization;

[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
[CompilerGenerated]
[DebuggerNonUserCode]
public class Printing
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
				ResourceManager resourceManager = new ResourceManager("NationalInstruments.X3.Localization.Printing", typeof(Printing).Assembly);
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

	public static string ContentSettingsLabel => ResourceManager.GetString("ContentSettingsLabel", resourceCulture);

	public static string CopiesLabel => ResourceManager.GetString("CopiesLabel", resourceCulture);

	public static string ForceLandscapeOptionDescription => ResourceManager.GetString("ForceLandscapeOptionDescription", resourceCulture);

	public static string ForceLandscapeOptionName => ResourceManager.GetString("ForceLandscapeOptionName", resourceCulture);

	public static string HideDatalogConfigurationPaletteOptionDescription => ResourceManager.GetString("HideDatalogConfigurationPaletteOptionDescription", resourceCulture);

	public static string HideDatalogConfigurationPaletteOptionName => ResourceManager.GetString("HideDatalogConfigurationPaletteOptionName", resourceCulture);

	public static string HideDatalogLegendOptionDescription => ResourceManager.GetString("HideDatalogLegendOptionDescription", resourceCulture);

	public static string HideDatalogLegendOptionName => ResourceManager.GetString("HideDatalogLegendOptionName", resourceCulture);

	public static string NormalLandscapeOptionDescription => ResourceManager.GetString("NormalLandscapeOptionDescription", resourceCulture);

	public static string NormalLandscapeOptionName => ResourceManager.GetString("NormalLandscapeOptionName", resourceCulture);

	public static string PrintButton => ResourceManager.GetString("PrintButton", resourceCulture);

	public static string PrintDialogTitle => ResourceManager.GetString("PrintDialogTitle", resourceCulture);

	public static string PrintSettingsLabel => ResourceManager.GetString("PrintSettingsLabel", resourceCulture);

	public static string ShowDatalogConfigurationPaletteOptionDescription => ResourceManager.GetString("ShowDatalogConfigurationPaletteOptionDescription", resourceCulture);

	public static string ShowDatalogConfigurationPaletteOptionName => ResourceManager.GetString("ShowDatalogConfigurationPaletteOptionName", resourceCulture);

	public static string ShowDatalogLegendOptionDescription => ResourceManager.GetString("ShowDatalogLegendOptionDescription", resourceCulture);

	public static string ShowDatalogLegendOptionName => ResourceManager.GetString("ShowDatalogLegendOptionName", resourceCulture);

	public static string ShowDiagramVisibleAreaOptionDescription => ResourceManager.GetString("ShowDiagramVisibleAreaOptionDescription", resourceCulture);

	public static string ShowDiagramVisibleAreaOptionName => ResourceManager.GetString("ShowDiagramVisibleAreaOptionName", resourceCulture);

	public static string ShowEntireDiagramOptionDescription => ResourceManager.GetString("ShowEntireDiagramOptionDescription", resourceCulture);

	public static string ShowEntireDiagramOptionName => ResourceManager.GetString("ShowEntireDiagramOptionName", resourceCulture);

	public static string TooltipPrintPreview => ResourceManager.GetString("TooltipPrintPreview", resourceCulture);

	internal Printing()
	{
	}
}
