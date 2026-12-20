namespace NationalInstruments.X3.BrickServerShared;

public class UploadFileFromDeviceRequest : BrickServerRequest
{
	public string FileName { get; set; }

	public FileStorageLocation? StorageLocation { get; set; }
}
