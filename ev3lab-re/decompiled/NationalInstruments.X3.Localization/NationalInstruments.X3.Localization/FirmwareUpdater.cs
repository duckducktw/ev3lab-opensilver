using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace NationalInstruments.X3.Localization;

[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
[DebuggerNonUserCode]
[CompilerGenerated]
public class FirmwareUpdater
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
				ResourceManager resourceManager = new ResourceManager("NationalInstruments.X3.Localization.FirmwareUpdater", typeof(FirmwareUpdater).Assembly);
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

	public static string AvailableFirmwareListLabel => ResourceManager.GetString("AvailableFirmwareListLabel", resourceCulture);

	public static string BrowseButtonText => ResourceManager.GetString("BrowseButtonText", resourceCulture);

	public static string CheckButtonText => ResourceManager.GetString("CheckButtonText", resourceCulture);

	public static string CurrentFirmwareVersion => ResourceManager.GetString("CurrentFirmwareVersion", resourceCulture);

	public static string DownloadingEV3Label => ResourceManager.GetString("DownloadingEV3Label", resourceCulture);

	public static string FirmwareFileFilter => ResourceManager.GetString("FirmwareFileFilter", resourceCulture);

	public static string FirmwareTitle => ResourceManager.GetString("FirmwareTitle", resourceCulture);

	public static string OnlineUpdatesLabel => ResourceManager.GetString("OnlineUpdatesLabel", resourceCulture);

	public static string PreparingEV3Label => ResourceManager.GetString("PreparingEV3Label", resourceCulture);

	public static string ProgressLabel => ResourceManager.GetString("ProgressLabel", resourceCulture);

	public static string Title => ResourceManager.GetString("Title", resourceCulture);

	internal FirmwareUpdater()
	{
	}
}
