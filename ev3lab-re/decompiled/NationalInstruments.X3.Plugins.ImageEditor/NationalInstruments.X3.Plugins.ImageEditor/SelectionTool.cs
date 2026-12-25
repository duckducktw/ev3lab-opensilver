using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;
using System.Windows.Media;

namespace NationalInstruments.X3.Plugins.ImageEditor;

public class SelectionTool : ToolBase
{
	private int? x1;

	private int? y1;

	private RectInt? selectionBounds;

	private bool isDraggingSelection;

	public override Color? PreviewColor
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return Color.FromArgb((byte)127, (byte)127, (byte)127, byte.MaxValue);
		}
	}

	public override void GridDragStarted(IToolContext context)
	{
		x1 = context.CursorX;
		y1 = context.CursorY;
		if (context.Selection != null && context.Selection.Any() && selectionBounds.HasValue && selectionBounds.Value.Contains(new PointInt(x1.Value, y1.Value)))
		{
			isDraggingSelection = true;
			context.BeginEdit();
			return;
		}
		DropSelection(context);
		using (context.PreviewGrid.Suspend())
		{
			context.PreviewGrid.SetAll(PixelState.Off);
			DrawSelectionArea(context.PreviewGrid, x1.Value, y1.Value, x1.Value, y1.Value);
		}
	}

	public override void GridDragEnded(IToolContext context)
	{
		if (!x1.HasValue || !y1.HasValue)
		{
			return;
		}
		if (isDraggingSelection)
		{
			isDraggingSelection = false;
			context.CompleteEdit();
			return;
		}
		LinkedList<PointInt> linkedList = new LinkedList<PointInt>();
		int num;
		int num2;
		if (x1.Value < context.CursorX)
		{
			num = x1.Value;
			num2 = context.CursorX;
		}
		else
		{
			num2 = x1.Value;
			num = context.CursorX;
		}
		int num3;
		int num4;
		if (y1.Value < context.CursorY)
		{
			num3 = y1.Value;
			num4 = context.CursorY;
		}
		else
		{
			num4 = y1.Value;
			num3 = context.CursorY;
		}
		if (num < 0)
		{
			num = 0;
		}
		if (num3 < 0)
		{
			num3 = 0;
		}
		if (num2 >= context.RealGridReadOnly.Width)
		{
			num2 = context.RealGridReadOnly.Width - 1;
		}
		if (num4 >= context.RealGridReadOnly.Height)
		{
			num4 = context.RealGridReadOnly.Height - 1;
		}
		PixelGrid pixelGrid = context.BeginEdit();
		using (pixelGrid.Suspend())
		{
			for (int i = num; i <= num2 && i < context.RealGridReadOnly.Width; i++)
			{
				for (int j = num3; j <= num4 && j < context.RealGridReadOnly.Height; j++)
				{
					if (context.RealGridReadOnly[i, j] == PixelState.On)
					{
						linkedList.AddLast(new PointInt(i, j));
						pixelGrid[i, j] = PixelState.Off;
					}
				}
			}
		}
		context.PreviewGrid.SetAll(PixelState.Off);
		if (linkedList.Any())
		{
			selectionBounds = RectInt.BoundingBox(linkedList);
			context.Selection = linkedList;
		}
		context.CompleteEdit();
		x1 = (y1 = (y1 = null));
	}

	public override void GridHoveredOver(IToolContext context)
	{
		bool flag = context.OverrideCursor != null;
		bool flag2 = selectionBounds.HasValue && selectionBounds.Value.Contains(new PointInt(context.CursorX, context.CursorY));
		if (flag ^ flag2)
		{
			context.OverrideCursor = (flag2 ? Cursors.Arrow : null);
		}
	}

	public override void GridDraggedOver(IToolContext context)
	{
		if (!x1.HasValue || !y1.HasValue)
		{
			return;
		}
		if (isDraggingSelection)
		{
			int dx = context.CursorX - x1.Value;
			int dy = context.CursorY - y1.Value;
			x1 = context.CursorX;
			y1 = context.CursorY;
			context.Selection = context.Selection.Select((PointInt point) => new PointInt(point.X + dx, point.Y + dy)).ToArray();
			return;
		}
		using (context.PreviewGrid.Suspend())
		{
			context.PreviewGrid.SetAll(PixelState.Off);
			DrawSelectionArea(context.PreviewGrid, x1.Value, y1.Value, context.CursorX, context.CursorY);
		}
	}

	public override void SelectionChanged(IToolContext context)
	{
		if (context.Selection != null && context.Selection.Any())
		{
			selectionBounds = RectInt.BoundingBox(context.Selection);
		}
		else
		{
			selectionBounds = null;
		}
		using (context.PreviewGrid.Suspend())
		{
			context.PreviewGrid.SetAll(PixelState.Off);
			if (context.Selection == null)
			{
				return;
			}
			foreach (PointInt item in context.Selection)
			{
				context.PreviewGrid[item] = PixelState.On;
			}
		}
	}

	protected void DrawSelectionArea(PixelGrid pixelGrid, int x1, int y1, int x2, int y2)
	{
		pixelGrid.DrawRect(x1, y1, x2 - x1, y2 - y1, PixelState.On, PenSize.Small);
	}

	private void DropSelection(IToolContext context)
	{
		if (context.Selection != null && context.Selection.Any())
		{
			PixelGrid pixelGrid = context.BeginEdit();
			using (pixelGrid.Suspend())
			{
				foreach (PointInt item in context.Selection)
				{
					pixelGrid[item] = PixelState.On;
				}
			}
		}
		context.Selection = null;
		selectionBounds = null;
		context.CompleteEdit();
	}

	public override void Aborted(IToolContext context)
	{
		DropSelection(context);
		x1 = (y1 = (y1 = null));
	}
}
