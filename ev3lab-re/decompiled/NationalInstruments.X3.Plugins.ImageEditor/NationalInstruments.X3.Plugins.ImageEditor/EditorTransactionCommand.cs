using System.Collections.Generic;

namespace NationalInstruments.X3.Plugins.ImageEditor;

public class EditorTransactionCommand : IEditorTransaction, IEditorCommand
{
	private PixelGrid oldGrid;

	private PixelGrid newGrid;

	private IEnumerable<PointInt> oldSelection;

	private IEnumerable<PointInt> newSelection;

	public void Execute(IEditorModel model)
	{
		model.MainGrid = newGrid;
		model.Selection = newSelection;
	}

	public void Revert(IEditorModel model)
	{
		model.MainGrid = oldGrid;
		model.Selection = oldSelection;
	}

	public void Begin(IEditorModel model)
	{
		oldGrid = model.MainGrid;
		oldSelection = model.Selection;
	}

	public void Commit(IEditorModel model)
	{
		newGrid = model.MainGrid;
		newSelection = model.Selection;
	}
}
