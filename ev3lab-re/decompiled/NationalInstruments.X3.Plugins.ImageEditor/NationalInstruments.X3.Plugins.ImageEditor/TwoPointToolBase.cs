namespace NationalInstruments.X3.Plugins.ImageEditor;

public abstract class TwoPointToolBase : ToolBase
{
	private int? x1;

	private int? y1;

	public override void GridDragStarted(IToolContext context)
	{
		x1 = context.CursorX;
		y1 = context.CursorY;
		using (context.PreviewGrid.Suspend())
		{
			context.PreviewGrid.SetAll(PixelState.Off);
			Draw(context.PreviewGrid, context.SelectedColor, context.PenSize, x1.Value, y1.Value, context.CursorX, context.CursorY);
		}
	}

	public override void GridDraggedOver(IToolContext context)
	{
		if (!x1.HasValue || !y1.HasValue)
		{
			return;
		}
		using (context.PreviewGrid.Suspend())
		{
			context.PreviewGrid.SetAll(PixelState.Off);
			Draw(context.PreviewGrid, context.SelectedColor, context.PenSize, x1.Value, y1.Value, context.CursorX, context.CursorY);
		}
	}

	public override void GridDragEnded(IToolContext context)
	{
		if (x1.HasValue && y1.HasValue)
		{
			PixelGrid pixelGrid = context.BeginEdit();
			Draw(pixelGrid, context.SelectedColor, context.PenSize, x1.Value, y1.Value, context.CursorX, context.CursorY);
			context.CompleteEdit();
			context.PreviewGrid.SetAll(PixelState.Off);
			x1 = (y1 = (y1 = null));
		}
	}

	protected abstract void Draw(PixelGrid pixelGrid, PixelState color, PenSize penSize, int x1, int y1, int x2, int y2);
}
