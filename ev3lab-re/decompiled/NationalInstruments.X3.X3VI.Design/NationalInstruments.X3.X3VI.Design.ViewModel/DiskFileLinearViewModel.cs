namespace NationalInstruments.X3.X3VI.Design.ViewModel;

public class DiskFileLinearViewModel : FileFolderLinearViewModel
{
	private string _name;

	public override string Name => _name;

	public string FilePath { get; private set; }

	public DiskFileLinearViewModel(string fileName, string filePath)
	{
		_name = fileName;
		FilePath = filePath;
		TabCount = 0;
	}
}
