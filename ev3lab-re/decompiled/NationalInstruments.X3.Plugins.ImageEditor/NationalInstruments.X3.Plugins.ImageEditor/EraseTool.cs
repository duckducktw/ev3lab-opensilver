using System;

namespace NationalInstruments.X3.Plugins.ImageEditor;

public class EraseTool : PenTool
{
	private int freqInhibitor;

	public override void GridTapped(IToolContext context)
	{
		points.AddLast(new Tuple<int, int>(context.CursorX, context.CursorY));
		PixelGrid pixelGrid = context.BeginEdit();
		using (pixelGrid.Suspend())
		{
			Draw(pixelGrid, PixelState.Off, context.PenSize);
		}
		context.CompleteEdit();
		Aborted(context);
	}

	public override void GridDraggedOver(IToolContext context)
	{
		if (freqInhibitor == 2)
		{
			freqInhibitor = 0;
			points.AddLast(new Tuple<int, int>(context.CursorX, context.CursorY));
			PixelGrid pixelGrid = context.BeginEdit();
			using (pixelGrid.Suspend())
			{
				Draw(pixelGrid, PixelState.Off, context.PenSize);
			}
			context.CompleteEdit();
		}
		freqInhibitor++;
	}

	public override void GridDragEnded(IToolContext context)
	{
		Aborted(context);
	}
}
