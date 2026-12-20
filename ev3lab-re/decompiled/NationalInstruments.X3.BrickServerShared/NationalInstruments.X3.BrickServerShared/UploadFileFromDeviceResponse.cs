using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.X3.BrickServerShared;

public class UploadFileFromDeviceResponse : BrickServerResponse
{
	[SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays", Justification = "False Positive")]
	public byte[] Data { get; set; }

	public bool Error { get; set; }
}
