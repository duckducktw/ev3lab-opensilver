using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace NationalInstruments.X3.Localization;

[CompilerGenerated]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
[DebuggerNonUserCode]
public class DeviceManager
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
				ResourceManager resourceManager = new ResourceManager("NationalInstruments.X3.Localization.DeviceManager", typeof(DeviceManager).Assembly);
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

	public static string ApplicationsFolderName => ResourceManager.GetString("ApplicationsFolderName", resourceCulture);

	public static string ApplicationsLabel => ResourceManager.GetString("ApplicationsLabel", resourceCulture);

	public static string BrickToggleButton => ResourceManager.GetString("BrickToggleButton", resourceCulture);

	public static string ByteAbbreviation => ResourceManager.GetString("ByteAbbreviation", resourceCulture);

	public static string CloseButton => ResourceManager.GetString("CloseButton", resourceCulture);

	public static string ComputerToggleButton => ResourceManager.GetString("ComputerToggleButton", resourceCulture);

	public static string ConnectionTypeLabel => ResourceManager.GetString("ConnectionTypeLabel", resourceCulture);

	public static string CopyButton => ResourceManager.GetString("CopyButton", resourceCulture);

	public static string DataLogFileManagerTitle => ResourceManager.GetString("DataLogFileManagerTitle", resourceCulture);

	public static string DateHeader => ResourceManager.GetString("DateHeader", resourceCulture);

	public static string DeleteAllButton => ResourceManager.GetString("DeleteAllButton", resourceCulture);

	public static string DeleteButton => ResourceManager.GetString("DeleteButton", resourceCulture);

	public static string DownloadButton => ResourceManager.GetString("DownloadButton", resourceCulture);

	public static string FirmwareLabel => ResourceManager.GetString("FirmwareLabel", resourceCulture);

	public static string FreeSpaceLabel => ResourceManager.GetString("FreeSpaceLabel", resourceCulture);

	public static string GigaByteAbbreviation => ResourceManager.GetString("GigaByteAbbreviation", resourceCulture);

	public static string ImportButton => ResourceManager.GetString("ImportButton", resourceCulture);

	public static string KiloByteAbbreviation => ResourceManager.GetString("KiloByteAbbreviation", resourceCulture);

	public static string MegaByteAbbreviation => ResourceManager.GetString("MegaByteAbbreviation", resourceCulture);

	public static string MemoryBrowserWindowTitle => ResourceManager.GetString("MemoryBrowserWindowTitle", resourceCulture);

	public static string NameHeader => ResourceManager.GetString("NameHeader", resourceCulture);

	public static string PasteButton => ResourceManager.GetString("PasteButton", resourceCulture);

	public static string ProjectsFolderName => ResourceManager.GetString("ProjectsFolderName", resourceCulture);

	public static string ProjectsLabel => ResourceManager.GetString("ProjectsLabel", resourceCulture);

	public static string SDCardToggleButton => ResourceManager.GetString("SDCardToggleButton", resourceCulture);

	public static string SizeHeader => ResourceManager.GetString("SizeHeader", resourceCulture);

	public static string TooltipAvailableBricks => ResourceManager.GetString("TooltipAvailableBricks", resourceCulture);

	public static string TooltipBatteryLevel => ResourceManager.GetString("TooltipBatteryLevel", resourceCulture);

	public static string TooltipBluetooth => ResourceManager.GetString("TooltipBluetooth", resourceCulture);

	public static string TooltipBrickInformation => ResourceManager.GetString("TooltipBrickInformation", resourceCulture);

	public static string TooltipBrickLayer => ResourceManager.GetString("TooltipBrickLayer", resourceCulture);

	public static string TooltipBrickName => ResourceManager.GetString("TooltipBrickName", resourceCulture);

	public static string TooltipCollapse => ResourceManager.GetString("TooltipCollapse", resourceCulture);

	public static string TooltipConnect => ResourceManager.GetString("TooltipConnect", resourceCulture);

	public static string TooltipDisconnect => ResourceManager.GetString("TooltipDisconnect", resourceCulture);

	public static string TooltipDownload => ResourceManager.GetString("TooltipDownload", resourceCulture);

	public static string TooltipDownloadRun => ResourceManager.GetString("TooltipDownloadRun", resourceCulture);

	public static string TooltipExpand => ResourceManager.GetString("TooltipExpand", resourceCulture);

	public static string TooltipHideBT => ResourceManager.GetString("TooltipHideBT", resourceCulture);

	public static string TooltipHideUSB => ResourceManager.GetString("TooltipHideUSB", resourceCulture);

	public static string TooltipHideWifi => ResourceManager.GetString("TooltipHideWifi", resourceCulture);

	public static string TooltipMemoryBar => ResourceManager.GetString("TooltipMemoryBar", resourceCulture);

	public static string TooltipMemoryBrowser => ResourceManager.GetString("TooltipMemoryBrowser", resourceCulture);

	public static string TooltipNoBrickConnected => ResourceManager.GetString("TooltipNoBrickConnected", resourceCulture);

	public static string TooltipPortValue => ResourceManager.GetString("TooltipPortValue", resourceCulture);

	public static string TooltipPortView => ResourceManager.GetString("TooltipPortView", resourceCulture);

	public static string TooltipRefresh => ResourceManager.GetString("TooltipRefresh", resourceCulture);

	public static string TooltipResetValue => ResourceManager.GetString("TooltipResetValue", resourceCulture);

	public static string TooltipRunSelected => ResourceManager.GetString("TooltipRunSelected", resourceCulture);

	public static string TooltipSelectInput => ResourceManager.GetString("TooltipSelectInput", resourceCulture);

	public static string TooltipShowBT => ResourceManager.GetString("TooltipShowBT", resourceCulture);

	public static string TooltipShowUSB => ResourceManager.GetString("TooltipShowUSB", resourceCulture);

	public static string TooltipShowWifi => ResourceManager.GetString("TooltipShowWifi", resourceCulture);

	public static string TooltipStop => ResourceManager.GetString("TooltipStop", resourceCulture);

	public static string TooltipUpload => ResourceManager.GetString("TooltipUpload", resourceCulture);

	public static string TooltipUSB => ResourceManager.GetString("TooltipUSB", resourceCulture);

	public static string TooltipWifi => ResourceManager.GetString("TooltipWifi", resourceCulture);

	public static string TooltipWirelessSetup => ResourceManager.GetString("TooltipWirelessSetup", resourceCulture);

	public static string UploadButton => ResourceManager.GetString("UploadButton", resourceCulture);

	internal DeviceManager()
	{
	}
}
