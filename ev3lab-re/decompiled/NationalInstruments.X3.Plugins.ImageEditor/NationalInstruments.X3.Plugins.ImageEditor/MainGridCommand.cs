namespace NationalInstruments.X3.Plugins.ImageEditor;

public class MainGridCommand : IEditorCommand
{
	private PixelGrid oldGrid;

	private PixelGrid newGrid;

	public MainGridCommand(PixelGrid newMainGrid)
	{
		newGrid = newMainGrid;
	}

	public void Execute(IEditorModel model)
	{
		oldGrid = model.MainGrid;
		model.MainGrid = newGrid;
	}

	public void Revert(IEditorModel model)
	{
		model.MainGrid = oldGrid;
	}
}
