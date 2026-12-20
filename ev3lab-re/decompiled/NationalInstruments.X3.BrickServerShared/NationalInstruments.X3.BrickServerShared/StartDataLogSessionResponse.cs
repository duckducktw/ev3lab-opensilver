namespace NationalInstruments.X3.BrickServerShared;

public class StartDataLogSessionResponse : BrickServerResponse
{
	public HighRateDatalogSessionInfo SessionInfo { get; set; }
}
