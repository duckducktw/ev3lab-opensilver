using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.X3.BrickServerShared;

public class WriteVMMemoryRequest : BrickServerRequest
{
	[SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays", Justification = "TODO")]
	public byte[] Data { get; set; }

	public int Segment { get; set; }

	public int Offset { get; set; }
}
