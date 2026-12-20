using System;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.X3.ClientInterfaces;

namespace NationalInstruments.X3.BrickServerShared;

public class BrickServerResponse : ClientResponse
{
	[SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "It's fine")]
	public static Type[] AllClasses => new Type[28]
	{
		typeof(BluetoothScanFinishedResponse),
		typeof(ConnectDeviceResponse),
		typeof(DataLogSessionDataResponse),
		typeof(DetectedHardwareResponse),
		typeof(DeviceListUpdateResponse),
		typeof(GetCurrentProgramNameResponse),
		typeof(GetConnectedDeviceInfoResponse),
		typeof(GetStorageInfoResponse),
		typeof(ErrorReportResponse),
		typeof(ListFilesResponse),
		typeof(LiveSensorResponse),
		typeof(PairedDevicesResponse),
		typeof(PingResponse),
		typeof(RenameDeviceResponse),
		typeof(ScanForDevicesResponse),
		typeof(ReadVMMemoryResponse),
		typeof(StartDataLogSessionResponse),
		typeof(StopDataLogSessionResponse),
		typeof(WriteVMMemoryResponse),
		typeof(UploadFileFromDeviceResponse),
		typeof(UpdateFirmwareResponse),
		typeof(SpeechRecognizedResponse),
		typeof(WifiTurnAdapterOnResponse),
		typeof(WifiSearchForAccessPointsResponse),
		typeof(WifiConnectToAccessPointResponse),
		typeof(CopyFileOnBrickResponse),
		typeof(DeleteFileFromBrickResponse),
		typeof(DownloadFileToDeviceResponse)
	};
}
