namespace NationalInstruments.X3.BrickServerShared;

public class HighRateDatalogSessionInfo
{
	public bool Error { get; set; }

	public FileStorageLocation StorageLocation { get; set; }

	public string ResolvedLogFilePath { get; set; }

	public HighRateDatalogSessionInfo()
	{
		Error = false;
		StorageLocation = FileStorageLocation.Brick;
		ResolvedLogFilePath = string.Empty;
	}
}
