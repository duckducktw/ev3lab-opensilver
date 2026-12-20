using System.Windows;
using System.Windows.Controls;
using Divelements.SandDock.Primitives;

namespace Divelements.SandDock.InteractiveDocking;

public class SplitWindowGroupOperation : DockingOperationBase
{
	private WindowGroup x2df2648551d39285;

	private DockSide x4f217665270fa928;

	public WindowGroup WindowGroup => x2df2648551d39285;

	public DockSide Side => x4f217665270fa928;

	internal override DockSituation x279bb9926f160988 => x2df2648551d39285.SelectedWindow.DockSituation;

	internal SplitWindowGroupOperation(WindowGroup windowGroup, DockSide side)
	{
		x2df2648551d39285 = windowGroup;
		x4f217665270fa928 = side;
	}

	internal override void xb82fe19b24eb0010(WindowGroup x45e7b4f4ed4ddeb2)
	{
		x2df2648551d39285.SplitForElement((FrameworkElement)(object)x45e7b4f4ed4ddeb2, x4f217665270fa928);
		x45e7b4f4ed4ddeb2.x408b3b58cf2ac7a9();
	}

	internal override void x84795d7d5447dcfc(SplitContainer xb400351c70c4d6d6)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		x2df2648551d39285.SplitForElement((FrameworkElement)(object)xb400351c70c4d6d6, x4f217665270fa928);
		foreach (FrameworkElement item in (PresentationFrameworkCollection<object>)(object)((ItemsControl)xb400351c70c4d6d6).Items)
		{
			FrameworkElement val = item;
			if (val is WindowGroup windowGroup)
			{
				windowGroup.x408b3b58cf2ac7a9();
			}
		}
	}

	internal override bool x07fc84161e9632ab(ToolWindow xa096e9bd1fdbb4eb, out FrameworkElement x4bbc2c453c470189, out Rect xda73fcb97c77d998, out x4025ca48d3c65c4e x520d41bf4dc059d1)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		x4bbc2c453c470189 = (FrameworkElement)(object)x2df2648551d39285;
		Size workingSize = ProportionalPanel.GetWorkingSize((FrameworkElement)(object)x2df2648551d39285);
		WindowGroup windowGroup = xa096e9bd1fdbb4eb.WindowGroup;
		Size workingSize2 = ProportionalPanel.GetWorkingSize((FrameworkElement)(object)windowGroup);
		double num2;
		if (x4f217665270fa928 == DockSide.Top || x4f217665270fa928 == DockSide.Bottom)
		{
			double num = workingSize2.Height / (workingSize2.Height + workingSize.Height);
			Size renderSize = ((UIElement)x2df2648551d39285).RenderSize;
			num2 = num * renderSize.Height;
		}
		else
		{
			double num3 = workingSize2.Width / (workingSize2.Width + workingSize.Width);
			Size renderSize2 = ((UIElement)x2df2648551d39285).RenderSize;
			num2 = num3 * renderSize2.Width;
		}
		if (x4f217665270fa928 == DockSide.Top)
		{
			Size renderSize3 = ((UIElement)x2df2648551d39285).RenderSize;
			xda73fcb97c77d998 = new Rect(0.0, 0.0, renderSize3.Width, num2);
		}
		else if (x4f217665270fa928 == DockSide.Right)
		{
			Size renderSize4 = ((UIElement)x2df2648551d39285).RenderSize;
			double num4 = renderSize4.Width - num2;
			double num5 = num2;
			Size renderSize5 = ((UIElement)x2df2648551d39285).RenderSize;
			xda73fcb97c77d998 = new Rect(num4, 0.0, num5, renderSize5.Height);
		}
		else if (x4f217665270fa928 == DockSide.Bottom)
		{
			Size renderSize6 = ((UIElement)x2df2648551d39285).RenderSize;
			double num6 = renderSize6.Height - num2;
			Size renderSize7 = ((UIElement)x2df2648551d39285).RenderSize;
			xda73fcb97c77d998 = new Rect(0.0, num6, renderSize7.Width, num2);
		}
		else
		{
			double num7 = num2;
			Size renderSize8 = ((UIElement)x2df2648551d39285).RenderSize;
			xda73fcb97c77d998 = new Rect(0.0, 0.0, num7, renderSize8.Height);
		}
		x520d41bf4dc059d1 = x4025ca48d3c65c4e.xba4e4c184d813a0d;
		return true;
	}
}
