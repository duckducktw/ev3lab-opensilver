namespace NationalInstruments.X3.Plugins.ImageEditor;

public class EllipseTool : TwoPointToolBase
{
	protected override void Draw(PixelGrid pixelGrid, PixelState color, PenSize penSize, int x1, int y1, int x2, int y2)
	{
		pixelGrid.DrawEllipse(x1, y1, x2 - x1, y2 - y1, color, penSize);
	}
}
