namespace NationalInstruments.X3.BrickServerShared;

public class UpdateFirmwareResponse : BrickServerResponse
{
	public int BytesSoFar { get; set; }

	public int BytesTotal { get; set; }

	public string Message { get; set; }

	public bool Problems { get; set; }

	public bool Done { get; set; }

	public bool Aborted { get; set; }
}
