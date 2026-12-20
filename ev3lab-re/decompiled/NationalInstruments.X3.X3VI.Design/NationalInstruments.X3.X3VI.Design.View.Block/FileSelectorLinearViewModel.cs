namespace NationalInstruments.X3.X3VI.Design.View.Block;

public class FileSelectorLinearViewModel
{
	public IFileSelectorDataViewModel Parent { get; private set; }

	public string Name { get; private set; }

	public FileSelectorFileType FileType { get; private set; }

	public int Level { get; private set; }

	public FileSelectorLinearViewModel(IFileSelectorDataViewModel parent, int level)
	{
		Parent = parent;
		Name = Parent.Name;
		FileType = Parent.FileType;
		Level = level;
	}

	public FileSelectorLinearViewModel(string name, FileSelectorFileType fileType, int level)
	{
		Name = name;
		FileType = fileType;
		Level = level;
	}
}
