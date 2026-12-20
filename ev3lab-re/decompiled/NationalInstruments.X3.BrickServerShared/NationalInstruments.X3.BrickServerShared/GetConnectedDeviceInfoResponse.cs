namespace NationalInstruments.X3.BrickServerShared;

public class GetConnectedDeviceInfoResponse : BrickServerResponse
{
	public ConnectedDeviceInfo DeviceInfoUpdate { get; set; }
}
