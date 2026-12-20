namespace NationalInstruments.X3.BrickServerShared;

public class WifiConnectToAccessPointResponse : BrickServerResponse
{
	public bool Success { get; set; }

	public WifiConnectionStatus Status { get; set; }
}
