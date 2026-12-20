namespace NationalInstruments.X3.BrickServerShared;

public class ConnectDeviceResponse : BrickServerResponse
{
	public ConnectionResult Result { get; set; }

	public string ConnectedTransport { get; set; }

	public string FirmwareVersionString { get; set; }
}
