using System;
using System.Windows;
using System.Windows.Controls;
using Divelements.SandDock.Primitives;

namespace Divelements.SandDock.InteractiveDocking;

public class CreateNewContainerOperation : DockingOperationBase
{
	private DockSite x7f72cb59f44fe44c;

	private DockSide x4f217665270fa928;

	private DockSiteEdge x3e4dcab61996c9ea;

	public DockSide Side => x4f217665270fa928;

	public DockSiteEdge Edge => x3e4dcab61996c9ea;

	internal override DockSituation x279bb9926f160988 => DockSituation.Docked;

	internal CreateNewContainerOperation(DockSite dockSite, DockSide side, DockSiteEdge edge)
	{
		x7f72cb59f44fe44c = dockSite;
		x4f217665270fa928 = side;
		x3e4dcab61996c9ea = edge;
	}

	public static double GetValidContentSize(DockSite dockSite, double contentSize, DockSide side)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (side == DockSide.Left || side == DockSide.Right)
		{
			Rect x6440a25c6ad098c = dockSite.x6440a25c6ad098c3;
			return Math.Max(Math.Min(contentSize, x6440a25c6ad098c.Width), ProportionalPanel.x5ee4c7a4e772b1da);
		}
		Rect x6440a25c6ad098c2 = dockSite.x6440a25c6ad098c3;
		return Math.Max(Math.Min(contentSize, x6440a25c6ad098c2.Height), ProportionalPanel.x5ee4c7a4e772b1da);
	}

	internal override void xb82fe19b24eb0010(WindowGroup x45e7b4f4ed4ddeb2)
	{
		SplitContainer splitContainer = x7f72cb59f44fe44c.CreateDockedSplitContainer(x4f217665270fa928, x3e4dcab61996c9ea, GetValidContentSize(x7f72cb59f44fe44c, x45e7b4f4ed4ddeb2.SelectedWindow.Metadata.DockedContentSize, x4f217665270fa928));
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)splitContainer).Items).Add((object)x45e7b4f4ed4ddeb2);
		x45e7b4f4ed4ddeb2.x408b3b58cf2ac7a9();
	}

	internal override void x84795d7d5447dcfc(SplitContainer xb400351c70c4d6d6)
	{
		FrameworkElement[] array = new FrameworkElement[((PresentationFrameworkCollection<object>)(object)((ItemsControl)xb400351c70c4d6d6).Items).Count];
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)xb400351c70c4d6d6).Items).CopyTo((object[])array, 0);
		double validContentSize = GetValidContentSize(x7f72cb59f44fe44c, xd679d9fc970c8f10.x19fa3ae70a75ea3c(xb400351c70c4d6d6)[0].Metadata.DockedContentSize, x4f217665270fa928);
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)xb400351c70c4d6d6).Items).Clear();
		SplitContainer splitContainer = x7f72cb59f44fe44c.CreateDockedSplitContainer(x4f217665270fa928, x3e4dcab61996c9ea, validContentSize);
		FrameworkElement[] array2 = array;
		foreach (FrameworkElement val in array2)
		{
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)splitContainer).Items).Add((object)val);
		}
		FrameworkElement[] array3 = array;
		foreach (FrameworkElement val2 in array3)
		{
			if (val2 is WindowGroup windowGroup)
			{
				windowGroup.x408b3b58cf2ac7a9();
			}
		}
	}

	internal override bool x07fc84161e9632ab(ToolWindow xa096e9bd1fdbb4eb, out FrameworkElement x4bbc2c453c470189, out Rect xda73fcb97c77d998, out x4025ca48d3c65c4e x520d41bf4dc059d1)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		x4bbc2c453c470189 = (FrameworkElement)(object)x7f72cb59f44fe44c;
		Rect val;
		if (x3e4dcab61996c9ea != DockSiteEdge.Inside)
		{
			Size renderSize = ((UIElement)x7f72cb59f44fe44c).RenderSize;
			double width = renderSize.Width;
			Size renderSize2 = ((UIElement)x7f72cb59f44fe44c).RenderSize;
			val = new Rect(0.0, 0.0, width, renderSize2.Height);
		}
		else
		{
			val = x7f72cb59f44fe44c.x6440a25c6ad098c3;
		}
		Rect val2 = val;
		double validContentSize = GetValidContentSize(x7f72cb59f44fe44c, xa096e9bd1fdbb4eb.Metadata.DockedContentSize, x4f217665270fa928);
		if (x4f217665270fa928 == DockSide.Top)
		{
			xda73fcb97c77d998 = new Rect(val2.X, val2.Y, val2.Width, validContentSize);
		}
		else if (x4f217665270fa928 == DockSide.Left)
		{
			xda73fcb97c77d998 = new Rect(val2.X, val2.Y, validContentSize, val2.Height);
		}
		else if (x4f217665270fa928 == DockSide.Right)
		{
			xda73fcb97c77d998 = new Rect(val2.Right - validContentSize, val2.Y, validContentSize, val2.Height);
		}
		else
		{
			xda73fcb97c77d998 = new Rect(val2.X, val2.Bottom - validContentSize, val2.Width, validContentSize);
		}
		x520d41bf4dc059d1 = x4025ca48d3c65c4e.xba4e4c184d813a0d;
		return true;
	}
}
