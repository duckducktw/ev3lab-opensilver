using System.Windows.Input;

namespace NationalInstruments.X3.Plugins.ImageEditor;

public class PanTool : ToolBase
{
	private int panxStart;

	private int panyStart;

	private int xStart;

	private int yStart;

	private int frequencyInhibitor;

	public override void GridHoveredOver(IToolContext context)
	{
		context.OverrideCursor = Cursors.Hand;
		base.GridHoveredOver(context);
	}

	public override void GridDragStarted(IToolContext context)
	{
		context.OverrideCursor = Cursors.Hand;
		panxStart = context.PanX;
		panyStart = context.PanY;
		xStart = context.CursorX;
		yStart = context.CursorY;
		base.GridDragStarted(context);
	}

	public override void GridDraggedOver(IToolContext context)
	{
		context.OverrideCursor = Cursors.Hand;
		frequencyInhibitor++;
		if (frequencyInhibitor == 3)
		{
			frequencyInhibitor = 0;
			context.PanX = panxStart + context.CursorX - xStart;
			context.PanY = panyStart + context.CursorY - yStart;
		}
		base.GridDraggedOver(context);
	}

	public override void GridDragEnded(IToolContext context)
	{
		context.OverrideCursor = Cursors.Hand;
		base.GridDragEnded(context);
	}
}
