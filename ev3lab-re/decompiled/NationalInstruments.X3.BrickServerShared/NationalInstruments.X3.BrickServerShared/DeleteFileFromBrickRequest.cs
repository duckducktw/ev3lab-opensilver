namespace NationalInstruments.X3.BrickServerShared;

public class DeleteFileFromBrickRequest : BrickServerRequest
{
	public string FilePath { get; set; }

	public FileStorageLocation StorageLocation { get; set; }
}
