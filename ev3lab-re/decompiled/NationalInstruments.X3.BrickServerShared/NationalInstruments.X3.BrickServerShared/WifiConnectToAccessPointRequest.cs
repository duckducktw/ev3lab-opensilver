namespace NationalInstruments.X3.BrickServerShared;

public class WifiConnectToAccessPointRequest : BrickServerRequest
{
	public string SSID { get; set; }

	public string Pin { get; set; }
}
