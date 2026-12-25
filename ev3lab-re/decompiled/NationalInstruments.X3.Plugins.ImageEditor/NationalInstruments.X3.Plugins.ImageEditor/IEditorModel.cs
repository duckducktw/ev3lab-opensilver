using System.Collections.Generic;

namespace NationalInstruments.X3.Plugins.ImageEditor;

public interface IEditorModel
{
	PixelGrid MainGrid { get; set; }

	PixelGrid PreviewGrid { get; set; }

	ITool CurrentTool { get; set; }

	IEnumerable<PointInt> Selection { get; set; }

	IEnumerable<PointInt> Clipboard { get; set; }
}
