using System;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.X3.ClientInterfaces;

namespace NationalInstruments.X3.BrickServerShared;

public abstract class BrickServerRequest : ClientRequest
{
	[SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "It's Fine.")]
	public static Type[] AllClasses => new Type[30]
	{
		typeof(AddRemovePortHardwareRequest),
		typeof(CleanProjectDirectoryRequest),
		typeof(ConnectDeviceRequest),
		typeof(DeleteFileFromBrickRequest),
		typeof(DownloadCompleteRequest),
		typeof(CopyFileOnBrickRequest),
		typeof(DisconnectDeviceRequest),
		typeof(DownloadFileToDeviceRequest),
		typeof(GetCurrentProgramNameRequest),
		typeof(GetStorageInfoRequest),
		typeof(ListFilesRequest),
		typeof(LiveSensorRequest),
		typeof(PairedDevicesRequest),
		typeof(PingRequest),
		typeof(PlayToneRequest),
		typeof(RenameDeviceRequest),
		typeof(ScanForDevicesRequest),
		typeof(ReadVMMemoryRequest),
		typeof(ResetPortCountRequest),
		typeof(RefreshBluetoothRequest),
		typeof(StartDataLogSessionRequest),
		typeof(StartProgramRequest),
		typeof(StopDataLogSessionRequest),
		typeof(StopProgramRequest),
		typeof(UploadFileFromDeviceRequest),
		typeof(UpdateFirmwareRequest),
		typeof(WriteVMMemoryRequest),
		typeof(WifiTurnAdapterOnRequest),
		typeof(WifiSearchForAccessPointsRequest),
		typeof(WifiConnectToAccessPointRequest)
	};
}
