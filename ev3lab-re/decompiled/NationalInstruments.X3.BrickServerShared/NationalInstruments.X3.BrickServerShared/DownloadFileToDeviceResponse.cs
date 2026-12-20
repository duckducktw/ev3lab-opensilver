namespace NationalInstruments.X3.BrickServerShared;

public class DownloadFileToDeviceResponse : BrickServerResponse
{
	public bool Error { get; set; }

	public bool InsufficientStorage { get; set; }

	public int ErrorCode { get; set; }
}
