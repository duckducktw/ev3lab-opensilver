using System.Collections.Generic;
using System.Linq;

namespace NationalInstruments.X3.Plugins.ImageEditor;

public class BatchCommand : IEditorCommand
{
	private readonly IEditorCommand[] commands;

	public BatchCommand(params IEditorCommand[] commands)
	{
		this.commands = commands;
	}

	public void Execute(IEditorModel model)
	{
		IEditorCommand[] array = commands;
		foreach (IEditorCommand editorCommand in array)
		{
			editorCommand.Execute(model);
		}
	}

	public void Revert(IEditorModel model)
	{
		foreach (IEditorCommand item in ((IEnumerable<IEditorCommand>)commands).Reverse())
		{
			item.Revert(model);
		}
	}
}
