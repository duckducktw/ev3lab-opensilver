namespace NationalInstruments.X3.BrickServerShared;

public class ListFilesRequest : BrickServerRequest
{
	public FileStorageLocation StorageLocation { get; set; }
}
