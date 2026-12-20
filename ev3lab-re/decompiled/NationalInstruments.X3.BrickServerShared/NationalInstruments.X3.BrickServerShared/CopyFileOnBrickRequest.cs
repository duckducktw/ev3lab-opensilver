namespace NationalInstruments.X3.BrickServerShared;

public class CopyFileOnBrickRequest : BrickServerRequest
{
	public string SourcePath { get; set; }

	public FileStorageLocation SourceStorageLocation { get; set; }

	public string DestinationPath { get; set; }

	public FileStorageLocation DestinationStorageLocation { get; set; }
}
