namespace NationalInstruments.X3.X3VI.Design.View.Block;

public class FileSelectorFileViewModel : IFileSelectorDataViewModel
{
	public string Name { get; private set; }

	public FileSelectorFileType FileType { get; private set; }

	public string ExternalPath { get; private set; }

	public FileSelectorFileViewModel(string fileName, FileSelectorFileType fileType)
	{
		Name = fileName;
		FileType = fileType;
	}

	public FileSelectorFileViewModel(string fileName, FileSelectorFileType fileType, string externalPath)
		: this(fileName, fileType)
	{
		ExternalPath = externalPath;
	}
}
