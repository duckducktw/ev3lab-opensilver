using System;
using System.Collections.Generic;

namespace NationalInstruments.X3.Plugins.ImageEditor;

public class PenTool : ToolBase
{
	protected LinkedList<Tuple<int, int>> points;

	public PenTool()
	{
		points = new LinkedList<Tuple<int, int>>();
	}

	public override void GridDragStarted(IToolContext context)
	{
		GridDraggedOver(context);
	}

	public override void GridDraggedOver(IToolContext context)
	{
		points.AddLast(new Tuple<int, int>(context.CursorX, context.CursorY));
		using (context.PreviewGrid.Suspend())
		{
			Draw(context.PreviewGrid, PixelState.On, context.PenSize);
		}
	}

	public override void GridDragEnded(IToolContext context)
	{
		PixelGrid pixelGrid = context.BeginEdit();
		using (pixelGrid.Suspend())
		{
			pixelGrid.Union(context.PreviewGrid);
		}
		context.CompleteEdit();
		Aborted(context);
	}

	public override void Aborted(IToolContext context)
	{
		points.Clear();
		context.PreviewGrid.SetAll(PixelState.Off);
	}

	protected void Draw(PixelGrid pixelGrid, PixelState color, PenSize penSize)
	{
		LinkedListNode<Tuple<int, int>> first = points.First;
		if (first == points.Last)
		{
			Tuple<int, int> value = first.Value;
			pixelGrid.DrawPoint(value.Item1, value.Item2, color, penSize);
			return;
		}
		LinkedListNode<Tuple<int, int>> last = points.Last;
		Tuple<int, int> value2 = points.Last.Previous.Value;
		Tuple<int, int> value3 = last.Value;
		pixelGrid.DrawLine(value2.Item1, value2.Item2, value3.Item1, value3.Item2, color, penSize);
	}
}
