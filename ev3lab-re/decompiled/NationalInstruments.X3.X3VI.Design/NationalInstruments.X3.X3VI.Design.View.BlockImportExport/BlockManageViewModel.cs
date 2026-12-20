namespace NationalInstruments.X3.X3VI.Design.View.BlockImportExport;

public class BlockManageViewModel
{
	public string Name { get; set; }

	public string Version { get; set; }

	public string Directory { get; set; }

	public BlockManageViewModel()
	{
	}

	public BlockManageViewModel(string name, string version, string directory)
	{
		Name = name;
		Version = version;
		Directory = directory;
	}
}
