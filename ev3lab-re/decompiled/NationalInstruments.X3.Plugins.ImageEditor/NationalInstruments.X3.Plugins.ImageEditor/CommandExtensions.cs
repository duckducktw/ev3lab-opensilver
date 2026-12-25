using System.Collections.Generic;

namespace NationalInstruments.X3.Plugins.ImageEditor;

public static class CommandExtensions
{
	public static void Update(this ICommandManager commandManager, PixelGrid newGrid, IEnumerable<PointInt> newSelection)
	{
		commandManager.Invoke(new BatchCommand(new MainGridCommand(newGrid), new SelectionCommand(newSelection)));
	}

	public static void UpdateSelection(this ICommandManager commandManager, IEnumerable<PointInt> newSelection)
	{
		commandManager.Invoke(new SelectionCommand(newSelection));
	}

	public static void Update(this ICommandManager commandManager, PixelGrid newGrid)
	{
		commandManager.Invoke(new MainGridCommand(newGrid));
	}
}
