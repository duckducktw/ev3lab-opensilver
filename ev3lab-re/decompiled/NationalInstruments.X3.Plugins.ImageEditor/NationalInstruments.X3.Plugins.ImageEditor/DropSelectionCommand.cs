using System.Collections.Generic;

namespace NationalInstruments.X3.Plugins.ImageEditor;

public class DropSelectionCommand : IEditorCommand
{
	private IEnumerable<PointInt> oldSelection;

	private PixelGrid oldGrid;

	public void Execute(IEditorModel model)
	{
		oldSelection = model.Selection;
		oldGrid = model.MainGrid.Clone();
		using (model.MainGrid.Suspend())
		{
			foreach (PointInt item in model.Selection)
			{
				model.MainGrid[item] = PixelState.On;
			}
		}
		model.Selection = null;
	}

	public void Revert(IEditorModel model)
	{
		model.Selection = oldSelection;
		model.MainGrid = oldGrid;
	}
}
