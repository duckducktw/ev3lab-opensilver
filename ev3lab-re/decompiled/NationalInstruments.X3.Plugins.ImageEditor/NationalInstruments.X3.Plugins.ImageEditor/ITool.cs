using System;
using System.Windows.Media;

namespace NationalInstruments.X3.Plugins.ImageEditor;

public interface ITool
{
	Color? PreviewColor { get; }

	void GridTapped(IToolContext context);

	void GridRightTapped(IToolContext context);

	void GridDraggedOver(IToolContext context);

	void GridDragEnded(IToolContext context);

	void GridDragStarted(IToolContext context);

	void GridHoveredOver(IToolContext context);

	void Aborted(IToolContext context);

	void KeyTyped(IToolContext context, string key);

	void SelectionChanged(IToolContext toolContext);
}
