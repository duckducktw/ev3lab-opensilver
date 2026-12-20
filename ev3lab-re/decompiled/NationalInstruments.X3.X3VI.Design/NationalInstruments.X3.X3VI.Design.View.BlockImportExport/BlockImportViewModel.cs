namespace NationalInstruments.X3.X3VI.Design.View.BlockImportExport;

public class BlockImportViewModel
{
	public string Name { get; set; }

	public string Version { get; set; }

	public string Path { get; set; }

	public BlockImportViewModel()
	{
	}

	public BlockImportViewModel(string name, string version, string path)
	{
		Name = name;
		Version = version;
		Path = path;
	}
}
