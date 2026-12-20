using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace Divelements.SandDock.Primitives;

[TemplateVisualState(GroupName = "DockSide", Name = "Left")]
[TemplateVisualState(GroupName = "DockSide", Name = "Right")]
[TemplateVisualState(GroupName = "DockSide", Name = "Bottom")]
[TemplateVisualState(GroupName = "DockSide", Name = "Top")]
public class PopupWindowHost : Control
{
	private class xf8b5f4a600fbe14f
	{
		public double x052c756e5c4782de;

		public double xdd3e677401b20831;

		public double xbf668cc6cab48980;
	}

	private Grid x3e24b7ce0cf3b0fb;

	private Splitter x1fcc0496164dd97a;

	private DockSite x7f72cb59f44fe44c;

	private DockSide xc67c8a7775a13b36;

	private WindowGroup x2df2648551d39285;

	private xf8b5f4a600fbe14f xcbe3d3f6a70b0b8f;

	private bool x5efe90d754601b85;

	public WindowGroup WindowGroup
	{
		get
		{
			return x2df2648551d39285;
		}
		internal set
		{
			if (value != x2df2648551d39285)
			{
				if (x2df2648551d39285 != null && x3e24b7ce0cf3b0fb != null)
				{
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)x3e24b7ce0cf3b0fb).Children).Remove((UIElement)(object)x2df2648551d39285);
				}
				if (x2df2648551d39285 != null)
				{
					x2df2648551d39285.xf5f5540058506dfb -= x94a037e54c82257b;
				}
				x2df2648551d39285 = value;
				if (x2df2648551d39285 != null && x3e24b7ce0cf3b0fb != null)
				{
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)x3e24b7ce0cf3b0fb).Children).Add((UIElement)(object)x2df2648551d39285);
				}
				if (x2df2648551d39285 != null)
				{
					x2df2648551d39285.xf5f5540058506dfb += x94a037e54c82257b;
				}
				((UIElement)this).InvalidateMeasure();
			}
		}
	}

	internal bool x1e1228f216d0de2b => xcbe3d3f6a70b0b8f != null;

	internal bool x41b6f11561b31448
	{
		get
		{
			return x5efe90d754601b85;
		}
		set
		{
			if (value != x5efe90d754601b85)
			{
				x5efe90d754601b85 = value;
			}
		}
	}

	static PopupWindowHost()
	{
	}

	internal PopupWindowHost(DockSite dockSite, DockSide dock)
	{
		x7f72cb59f44fe44c = dockSite;
		xc67c8a7775a13b36 = dock;
		base.DefaultStyleKey = typeof(PopupWindowHost);
	}

	public override void OnApplyTemplate()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected Obj, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected Obj, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected Obj, but got Unknown
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Expected Obj, but got Unknown
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Expected Obj, but got Unknown
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Expected Obj, but got Unknown
		base.OnApplyTemplate();
		if (x3e24b7ce0cf3b0fb != null && x2df2648551d39285 != null)
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)x3e24b7ce0cf3b0fb).Children).Remove((UIElement)(object)x2df2648551d39285);
		}
		if (x1fcc0496164dd97a != null)
		{
			x1fcc0496164dd97a.DragStarted -= xa9fe46b8a81852ff;
			x1fcc0496164dd97a.DragDelta -= xf607bc8234ddce7c;
			x1fcc0496164dd97a.DragCompleted -= x0e21c9841a6511fc;
			x1fcc0496164dd97a.xe7b96db1194cce56 -= xe42425157406d0f9;
		}
		DependencyObject templateChild = base.GetTemplateChild("ContentHost");
		x3e24b7ce0cf3b0fb = (Grid)(object)((templateChild is Grid) ? templateChild : null);
		x1fcc0496164dd97a = base.GetTemplateChild("Splitter") as Splitter;
		if (x3e24b7ce0cf3b0fb != null && x2df2648551d39285 != null)
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)x3e24b7ce0cf3b0fb).Children).Add((UIElement)(object)x2df2648551d39285);
		}
		if (x1fcc0496164dd97a != null)
		{
			x1fcc0496164dd97a.DragStarted += xa9fe46b8a81852ff;
			x1fcc0496164dd97a.DragDelta += xf607bc8234ddce7c;
			x1fcc0496164dd97a.DragCompleted += x0e21c9841a6511fc;
			x1fcc0496164dd97a.xe7b96db1194cce56 += xe42425157406d0f9;
		}
		if (xc67c8a7775a13b36 == DockSide.Left)
		{
			VisualStateManager.GoToState((Control)(object)this, "Left", false);
		}
		else if (xc67c8a7775a13b36 != DockSide.Right)
		{
			if (xc67c8a7775a13b36 == DockSide.Top)
			{
				VisualStateManager.GoToState((Control)(object)this, "Top", false);
			}
			else
			{
				VisualStateManager.GoToState((Control)(object)this, "Bottom", false);
			}
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "Right", false);
		}
	}

	private void xe42425157406d0f9(object xe0292b9ed559da7d, EventArgs xfbf34718e704c6bc)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		x1fcc0496164dd97a.x1f9e4fc6efbdfe39 = (UIElement)((FrameworkElement)this).Parent;
	}

	private void x0e21c9841a6511fc(object xe0292b9ed559da7d, DragCompletedEventArgs xfbf34718e704c6bc)
	{
		xcbe3d3f6a70b0b8f = null;
	}

	private void xf607bc8234ddce7c(object xe0292b9ed559da7d, DragDeltaEventArgs xfbf34718e704c6bc)
	{
		if (xcbe3d3f6a70b0b8f != null && WindowGroup != null && WindowGroup.SelectedWindow != null)
		{
			xcbe3d3f6a70b0b8f.xdd3e677401b20831 += ((xc67c8a7775a13b36 == DockSide.Left || xc67c8a7775a13b36 == DockSide.Right) ? xfbf34718e704c6bc.HorizontalChange : xfbf34718e704c6bc.VerticalChange);
			double num = xcbe3d3f6a70b0b8f.xdd3e677401b20831;
			if (xc67c8a7775a13b36 == DockSide.Right || xc67c8a7775a13b36 == DockSide.Bottom)
			{
				num = 0.0 - num;
			}
			num = Math.Max(num, ProportionalPanel.x5ee4c7a4e772b1da - xcbe3d3f6a70b0b8f.x052c756e5c4782de);
			num = Math.Min(num, xcbe3d3f6a70b0b8f.xbf668cc6cab48980);
			WindowGroup.SelectedWindow.PopupSize = xcbe3d3f6a70b0b8f.x052c756e5c4782de + num;
		}
	}

	private void xa9fe46b8a81852ff(object xe0292b9ed559da7d, DragStartedEventArgs xfbf34718e704c6bc)
	{
		if (WindowGroup != null && WindowGroup.SelectedWindow != null)
		{
			xcbe3d3f6a70b0b8f = new xf8b5f4a600fbe14f();
			xcbe3d3f6a70b0b8f.x052c756e5c4782de = WindowGroup.SelectedWindow.PopupSize;
			xcbe3d3f6a70b0b8f.xbf668cc6cab48980 = x04bb46761eff0ecd();
		}
	}

	private double x04bb46761eff0ecd()
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		GeneralTransform val;
		try
		{
			val = x7f72cb59f44fe44c.x533844c6c4dc7b79((UIElement)(object)this);
		}
		catch
		{
			return 0.0;
		}
		switch (xc67c8a7775a13b36)
		{
		default:
		{
			Point val5 = val.Transform(new Point(0.0, 0.0));
			return val5.X - ProportionalPanel.x5ee4c7a4e772b1da;
		}
		case DockSide.Left:
		{
			double actualWidth = ((FrameworkElement)x7f72cb59f44fe44c).ActualWidth;
			Point val4 = val.Transform(new Point(((FrameworkElement)this).ActualWidth, 0.0));
			return actualWidth - val4.X - ProportionalPanel.x5ee4c7a4e772b1da;
		}
		case DockSide.Bottom:
		{
			Point val3 = val.Transform(new Point(0.0, 0.0));
			return val3.Y - ProportionalPanel.x5ee4c7a4e772b1da;
		}
		case DockSide.Top:
		{
			double actualHeight = ((FrameworkElement)x7f72cb59f44fe44c).ActualHeight;
			Point val2 = val.Transform(new Point(((FrameworkElement)this).ActualHeight, 0.0));
			return actualHeight - val2.Y - ProportionalPanel.x5ee4c7a4e772b1da;
		}
		}
	}

	protected override void OnMouseEnter(MouseEventArgs e)
	{
		base.OnMouseEnter(e);
		x41b6f11561b31448 = true;
	}

	protected override void OnMouseLeave(MouseEventArgs e)
	{
		base.OnMouseLeave(e);
		x41b6f11561b31448 = false;
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		if (WindowGroup != null && WindowGroup.SelectedWindow != null)
		{
			double num = ((xc67c8a7775a13b36 != DockSide.Left && xc67c8a7775a13b36 != DockSide.Right) ? availableSize.Height : availableSize.Width);
			double num2 = WindowGroup.SelectedWindow.PopupSize;
			if (num < num2)
			{
				num2 = num;
				WindowGroup.SelectedWindow.PopupSize = num2;
			}
			availableSize = ((xc67c8a7775a13b36 != DockSide.Left && xc67c8a7775a13b36 != DockSide.Right) ? new Size(availableSize.Width, num2) : new Size(num2, availableSize.Height));
			base.MeasureOverride(availableSize);
			return availableSize;
		}
		return new Size(0.0, 0.0);
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return base.ArrangeOverride(finalSize);
	}

	private void x94a037e54c82257b(object xe0292b9ed559da7d, EventArgs xfbf34718e704c6bc)
	{
		((UIElement)this).InvalidateMeasure();
	}
}
