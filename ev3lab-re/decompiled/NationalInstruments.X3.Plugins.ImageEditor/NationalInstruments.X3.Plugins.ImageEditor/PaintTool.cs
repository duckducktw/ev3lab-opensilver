namespace NationalInstruments.X3.Plugins.ImageEditor;

public class PaintTool : ToolBase
{
	public override void GridTapped(IToolContext context)
	{
		PixelGrid pixelGrid = context.BeginEdit();
		pixelGrid.BrushfireFill(context.CursorX, context.CursorY, context.SelectedColor);
		context.CompleteEdit();
	}
}
