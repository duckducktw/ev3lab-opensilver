using System.Collections.Generic;

namespace NationalInstruments.X3.BrickServerShared;

public sealed class ScanForDevicesResponse : BrickServerResponse
{
	public List<AvailableDeviceInfo> AvailableDevices { get; set; }

	public bool BluetoothScanning { get; set; }
}
