using System.Collections.Generic;

namespace NationalInstruments.X3.BrickServerShared;

public class PairedDevicesResponse : BrickServerResponse
{
	public List<PairedDeviceInfo> PairedDevices { get; set; }
}
