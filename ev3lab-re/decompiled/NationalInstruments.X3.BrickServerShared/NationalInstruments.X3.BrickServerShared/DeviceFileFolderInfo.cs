using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.X3.BrickServerShared;

public class DeviceFileFolderInfo
{
	public string Name { get; set; }

	public bool IsFolder { get; set; }

	public int FileSize { get; set; }

	[SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays", Justification = "This is a byte array to match the signature in System.Security.Cryptography.MD5")]
	public byte[] FileChecksum { get; set; }

	public bool ReadOnly { get; set; }
}
