using System.Collections.Generic;
using System.Windows.Input;

namespace NationalInstruments.X3.Plugins.ImageEditor;

public interface IToolContext
{
	int CursorX { get; }

	int CursorY { get; }

	int PanX { get; set; }

	int PanY { get; set; }

	PixelGrid PreviewGrid { get; }

	IReadOnlyPixelGrid<PixelState> RealGridReadOnly { get; }

	PixelState SelectedColor { get; }

	PenSize PenSize { get; }

	TextSize TextSize { get; }

	IEnumerable<PointInt> Selection { get; set; }

	Cursor OverrideCursor { get; set; }

	PixelGrid BeginEdit();

	void CompleteEdit();
}
