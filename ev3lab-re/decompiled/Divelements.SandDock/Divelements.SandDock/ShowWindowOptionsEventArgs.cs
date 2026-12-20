using System.Windows;

namespace Divelements.SandDock;

public class ShowWindowOptionsEventArgs : ToolWindowEventArgs
{
	private UIElement x1ab75529f0362be8;

	private Rect x7eb0a5c5cc38155e;

	public Rect PlacementRectangle
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return x7eb0a5c5cc38155e;
		}
	}

	public UIElement PlacementTarget => x1ab75529f0362be8;

	internal ShowWindowOptionsEventArgs(ToolWindow window, UIElement placementTarget, Rect placementRectangle)
		: base(window)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		x1ab75529f0362be8 = placementTarget;
		x7eb0a5c5cc38155e = placementRectangle;
	}
}
