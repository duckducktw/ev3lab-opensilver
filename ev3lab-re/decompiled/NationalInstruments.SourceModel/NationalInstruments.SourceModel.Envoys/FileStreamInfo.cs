using System.IO;

namespace NationalInstruments.SourceModel.Envoys;

public class FileStreamInfo
{
	public string StorageName { get; private set; }

	public string FileName { get; private set; }

	public Stream FileStream { get; private set; }

	public FileStreamInfo(string storageName, string fileName, Stream fileStream)
	{
		StorageName = storageName;
		FileName = fileName;
		FileStream = fileStream;
	}
}
