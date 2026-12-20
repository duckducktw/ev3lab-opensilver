namespace NationalInstruments.X3.BrickServerShared;

public class UpdateFirmwareRequest : BrickServerRequest
{
	public string FileName { get; set; }

	public bool Abort { get; set; }
}
