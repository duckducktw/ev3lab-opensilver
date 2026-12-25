using System.Text;

namespace NationalInstruments.X3.Plugins.ImageEditor;

public class TextTool : ToolBase
{
	private StringBuilder message;

	private int x;

	private int y;

	public override void GridTapped(IToolContext context)
	{
		if (message != null)
		{
			Aborted(context);
		}
		message = new StringBuilder(string.Empty);
		x = context.CursorX;
		y = context.CursorY;
		using (context.PreviewGrid.Suspend())
		{
			context.PreviewGrid.SetAll(PixelState.Off);
			Draw(context.PreviewGrid, PixelState.On, (int)context.TextSize, includePrompt: true);
		}
	}

	public override void KeyTyped(IToolContext context, string key)
	{
		if (message == null)
		{
			return;
		}
		if (key == "\r")
		{
			Commit(context);
			return;
		}
		switch (key)
		{
		case "\b":
			if (message.Length > 0)
			{
				message = message.Remove(message.Length - 1, 1);
			}
			break;
		default:
			message.Append(key);
			break;
		case "\t":
			break;
		}
		using (context.PreviewGrid.Suspend())
		{
			context.PreviewGrid.SetAll(PixelState.Off);
			Draw(context.PreviewGrid, PixelState.On, (int)context.TextSize, includePrompt: true);
		}
	}

	public override void Aborted(IToolContext context)
	{
		if (message != null && !string.IsNullOrWhiteSpace(message.ToString()))
		{
			Commit(context);
		}
	}

	private void Commit(IToolContext context)
	{
		PixelGrid grid = context.BeginEdit();
		Draw(grid, context.SelectedColor, (int)context.TextSize, includePrompt: false);
		context.CompleteEdit();
		Reset(context);
	}

	private void Reset(IToolContext context)
	{
		if (message != null)
		{
			message = null;
			context.PreviewGrid.SetAll(PixelState.Off);
		}
	}

	private void Draw(PixelGrid grid, PixelState color, int textSize, bool includePrompt)
	{
		grid.DrawString(message.ToString() + (includePrompt ? "_" : string.Empty), x, y, textSize, 3, 0.2589, color);
	}
}
