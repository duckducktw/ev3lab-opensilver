using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.X3.BrickServerShared;

public class DownloadFileToDeviceRequest : BrickServerRequest
{
	public FileStorageLocation? StorageLocation { get; set; }

	public string FilePath { get; set; }

	[SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays", Justification = "False Positive")]
	public byte[] Data { get; set; }

	public bool Overwrite { get; set; }
}
