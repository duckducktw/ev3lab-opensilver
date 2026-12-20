namespace NationalInstruments.GuidedHelpFramework.Model;

public class DiskPathOrMediaDictionaryData
{
	public bool IsDiskPath => FilePath != null;

	public string Key { get; set; }

	public string FilePath { get; set; }

	public byte[] Data { get; set; }

	public DiskPathOrMediaDictionaryData(string filePath)
	{
		FilePath = filePath;
	}

	public DiskPathOrMediaDictionaryData(byte[] data)
	{
		Data = data;
	}
}
