namespace NationalInstruments.X3.BrickServerShared;

public class ReadVMMemoryRequest : BrickServerRequest
{
	public int Segment { get; set; }

	public int Offset { get; set; }

	public int NumberBytesToRead { get; set; }

	public bool IsHandle { get; set; }
}
