namespace NationalInstruments.X3.BrickServerShared;

public class RenameDeviceRequest : BrickServerRequest
{
	public string NewName { get; set; }
}
