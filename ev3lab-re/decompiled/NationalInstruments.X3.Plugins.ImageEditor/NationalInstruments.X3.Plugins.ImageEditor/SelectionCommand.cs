using System.Collections.Generic;

namespace NationalInstruments.X3.Plugins.ImageEditor;

public class SelectionCommand : IEditorCommand
{
	private IEnumerable<PointInt> oldSelection;

	private IEnumerable<PointInt> newSelection;

	public SelectionCommand(IEnumerable<PointInt> newSelection)
	{
		this.newSelection = newSelection;
	}

	public void Execute(IEditorModel model)
	{
		oldSelection = model.Selection;
		model.Selection = newSelection;
	}

	public void Revert(IEditorModel model)
	{
		model.Selection = oldSelection;
	}
}
