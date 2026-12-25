namespace NationalInstruments.X3.Plugins.ImageEditor;

public class LineTool : TwoPointToolBase
{
	protected override void Draw(PixelGrid pixelGrid, PixelState color, PenSize penSize, int x1, int y1, int x2, int y2)
	{
		pixelGrid.DrawLine(x1, y1, x2, y2, color, penSize);
	}
}
