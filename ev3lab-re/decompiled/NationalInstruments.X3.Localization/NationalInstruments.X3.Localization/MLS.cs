using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace NationalInstruments.X3.Localization;

[DebuggerNonUserCode]
[CompilerGenerated]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
public class MLS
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
				ResourceManager resourceManager = new ResourceManager("NationalInstruments.X3.Localization.MLS", typeof(MLS).Assembly);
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

	public static string FeatureNotIncluded => ResourceManager.GetString("FeatureNotIncluded", resourceCulture);

	public static string FirmwareUpdate => ResourceManager.GetString("FirmwareUpdate", resourceCulture);

	public static string FirmwareUpdateCheckUpdatesAvailable => ResourceManager.GetString("FirmwareUpdateCheckUpdatesAvailable", resourceCulture);

	public static string FirmwareUpdateCheckUpdatesAvailableLinkText => ResourceManager.GetString("FirmwareUpdateCheckUpdatesAvailableLinkText", resourceCulture);

	public static string FirmwareUpdateHideDetails => ResourceManager.GetString("FirmwareUpdateHideDetails", resourceCulture);

	public static string FirmwareUpdateRemindLater => ResourceManager.GetString("FirmwareUpdateRemindLater", resourceCulture);

	public static string FirmwareUpdateShowDetails => ResourceManager.GetString("FirmwareUpdateShowDetails", resourceCulture);

	public static string FirmwareUpdateVersion => ResourceManager.GetString("FirmwareUpdateVersion", resourceCulture);

	public static string LockIcon => ResourceManager.GetString("LockIcon", resourceCulture);

	public static string SoftwareUpdateCheckUpdatesAvailableLinkText => ResourceManager.GetString("SoftwareUpdateCheckUpdatesAvailableLinkText", resourceCulture);

	public static string UpdateMultipleChecksUpdatesAvailable => ResourceManager.GetString("UpdateMultipleChecksUpdatesAvailable", resourceCulture);

	public static string UpdateSingleCheckUpdatesAvailable => ResourceManager.GetString("UpdateSingleCheckUpdatesAvailable", resourceCulture);

	internal MLS()
	{
	}
}
