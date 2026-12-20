using System.IO;

namespace NationalInstruments.X3.X3VI.Design.View.ImportBrickProgram;

public class ImportBrickProgramViewModel
{
	public string Text => Name;

	public string Name => Path.GetFileNameWithoutExtension(BrickPath);

	public string BrickPath { get; private set; }

	public ImportBrickProgramViewModel(string brickPath)
	{
		BrickPath = brickPath;
	}
}
