namespace NationalInstruments.X3.BrickServerShared;

public class WifiTurnAdapterOnResponse : BrickServerResponse
{
	public bool WifiAdapterConnected { get; set; }

	public bool WifiAdapterOn { get; set; }
}
