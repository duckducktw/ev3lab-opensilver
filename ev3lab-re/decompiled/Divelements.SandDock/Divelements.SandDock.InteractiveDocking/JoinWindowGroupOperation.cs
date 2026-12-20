using System.Windows;
using System.Windows.Controls;

namespace Divelements.SandDock.InteractiveDocking;

public class JoinWindowGroupOperation : DockingOperationBase
{
	private WindowGroup x2df2648551d39285;

	private int xb9b45c47f3e94991 = -1;

	public WindowGroup WindowGroup => x2df2648551d39285;

	internal override DockSituation x279bb9926f160988 => x2df2648551d39285.SelectedWindow.DockSituation;

	internal JoinWindowGroupOperation(WindowGroup windowGroup)
	{
		x2df2648551d39285 = windowGroup;
	}

	internal JoinWindowGroupOperation(WindowGroup windowGroup, int insertionIndex)
		: this(windowGroup)
	{
		xb9b45c47f3e94991 = insertionIndex;
	}

	private int x259d21cdec19b1cf()
	{
		if (xb9b45c47f3e94991 > ((PresentationFrameworkCollection<object>)(object)((ItemsControl)WindowGroup).Items).Count || xb9b45c47f3e94991 < 0)
		{
			return ((PresentationFrameworkCollection<object>)(object)((ItemsControl)WindowGroup).Items).Count;
		}
		return xb9b45c47f3e94991;
	}

	internal override void xb82fe19b24eb0010(WindowGroup x45e7b4f4ed4ddeb2)
	{
		ToolWindow[] array = new ToolWindow[x45e7b4f4ed4ddeb2.Windows.Count];
		x45e7b4f4ed4ddeb2.Windows.CopyTo(array, 0);
		ToolWindow[] array2 = array;
		foreach (ToolWindow x76b3d9d2638e5ecd in array2)
		{
			xd679d9fc970c8f10.x8efc33a82e1d8d84(x76b3d9d2638e5ecd);
		}
		ToolWindow[] array3 = array;
		foreach (ToolWindow item in array3)
		{
			x2df2648551d39285.Windows.Insert(x259d21cdec19b1cf(), item);
		}
		x2df2648551d39285.x408b3b58cf2ac7a9();
	}

	internal override void x84795d7d5447dcfc(SplitContainer xb400351c70c4d6d6)
	{
		ToolWindow[] array = xd679d9fc970c8f10.x19fa3ae70a75ea3c(xb400351c70c4d6d6);
		ToolWindow[] array2 = array;
		foreach (ToolWindow toolWindow in array2)
		{
			xd679d9fc970c8f10.x8efc33a82e1d8d84(toolWindow);
			x2df2648551d39285.Windows.Insert(x259d21cdec19b1cf(), toolWindow);
		}
		x2df2648551d39285.x408b3b58cf2ac7a9();
	}

	internal override bool x07fc84161e9632ab(ToolWindow xa096e9bd1fdbb4eb, out FrameworkElement x4bbc2c453c470189, out Rect xda73fcb97c77d998, out x4025ca48d3c65c4e x520d41bf4dc059d1)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		x4bbc2c453c470189 = (FrameworkElement)(object)x2df2648551d39285;
		xda73fcb97c77d998 = new Rect(new Point(0.0, 0.0), ((UIElement)x2df2648551d39285).RenderSize);
		x520d41bf4dc059d1 = x4025ca48d3c65c4e.x52cffb079963bcb2;
		return true;
	}
}
