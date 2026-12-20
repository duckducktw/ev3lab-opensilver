using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Browser;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using Divelements.Licensing;

namespace Divelements.SandDock.Primitives;

public class DockSitePanel : Panel
{
	private class xf8b5f4a600fbe14f
	{
		public DockedSplitContainer xd301f1060b3751dc;

		public double xdd3e677401b20831;

		public double xa448b10a5de85662;

		public Size x6562508ce3eb0efe;

		public xf8b5f4a600fbe14f(DockedSplitContainer splitContainer)
		{
			xd301f1060b3751dc = splitContainer;
			xa448b10a5de85662 = splitContainer.ContentSize;
		}
	}

	private DockSite x7f72cb59f44fe44c;

	private Dictionary<DockedSplitContainer, Splitter> x366d4cf7098f9c63;

	private Rect x49d9206072fdc5a9;

	private xf8b5f4a600fbe14f xcbe3d3f6a70b0b8f;

	private TextBlock xf585dd9abe5feca3;

	public Rect RemainingClientBounds
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return x49d9206072fdc5a9;
		}
	}

	public DockSite DockSite
	{
		get
		{
			return x7f72cb59f44fe44c;
		}
		internal set
		{
			if (value == x7f72cb59f44fe44c)
			{
				return;
			}
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Clear();
			x7f72cb59f44fe44c = value;
			if (x7f72cb59f44fe44c == null)
			{
				return;
			}
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add((UIElement)(object)x7f72cb59f44fe44c.x3f9164416029b6fd(DockSide.Left));
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add((UIElement)(object)x7f72cb59f44fe44c.x3f9164416029b6fd(DockSide.Right));
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add((UIElement)(object)x7f72cb59f44fe44c.x3f9164416029b6fd(DockSide.Top));
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add((UIElement)(object)x7f72cb59f44fe44c.x3f9164416029b6fd(DockSide.Bottom));
			foreach (DockedSplitContainer item in x7f72cb59f44fe44c.xe8d20bb87729706c)
			{
				x2718b7ae985b925a(item);
			}
			if (x7f72cb59f44fe44c.VisualContent != null)
			{
				Divelements.SandDock.OpenSilverCompat.AddChild((Panel)this, x7f72cb59f44fe44c.VisualContent);
			}
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add((UIElement)(object)x7f72cb59f44fe44c.x595bc0358158cf38(DockSide.Left));
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add((UIElement)(object)x7f72cb59f44fe44c.x595bc0358158cf38(DockSide.Right));
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add((UIElement)(object)x7f72cb59f44fe44c.x595bc0358158cf38(DockSide.Top));
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add((UIElement)(object)x7f72cb59f44fe44c.x595bc0358158cf38(DockSide.Bottom));
			if (!x82d9ac98ca71b857.x08d5ab2a795e82ff)
			{
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add((UIElement)(object)xf585dd9abe5feca3);
			}
		}
	}

	internal event EventHandler x0771bae1ba2f8617;

	public DockSitePanel()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected Obj, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		x366d4cf7098f9c63 = new Dictionary<DockedSplitContainer, Splitter>();
		xf585dd9abe5feca3 = new TextBlock();
		Canvas.SetZIndex((UIElement)(object)xf585dd9abe5feca3, 999);
		xf585dd9abe5feca3.Text = "unregistered";
		xf585dd9abe5feca3.Foreground = (Brush)new SolidColorBrush(Color.FromArgb((byte)30, (byte)0, (byte)0, (byte)0));
		xf585dd9abe5feca3.FontSize = 16.0;
		((FrameworkElement)xf585dd9abe5feca3).HorizontalAlignment = (HorizontalAlignment)2;
		((FrameworkElement)xf585dd9abe5feca3).VerticalAlignment = (VerticalAlignment)2;
		((UIElement)xf585dd9abe5feca3).IsHitTestVisible = false;
		xf585dd9abe5feca3.Padding = new Thickness(8.0);
		if (HtmlPage.IsEnabled && HtmlPage.Document.DocumentUri.Host.ToLower().IndexOf("divelements") != -1)
		{
			xf585dd9abe5feca3.Text = "demo";
		}
	}

	internal void x8223ac2ccd62f481(EventArgs xfbf34718e704c6bc)
	{
		if (x0771bae1ba2f8617 != null)
		{
			x0771bae1ba2f8617(this, xfbf34718e704c6bc);
		}
	}

	// OpenSilver's ItemsControl adds its items as logical children (ItemCollection.AddOverride -> AddLogicalChild),
	// so a VisualContent that is also an item of the DockSite cannot be added to this Panel's Children
	// ("element is already the logical child of another element"). Silverlight never parented items this way.
	private static void DetachLogicalParent(UIElement element)
	{
		FrameworkElement fe = element as FrameworkElement;
		if (fe == null)
		{
			return;
		}
		DependencyObject parent = fe.Parent;
		if (parent == null)
		{
			return;
		}
		System.Reflection.MethodInfo method = typeof(FrameworkElement).GetMethod("RemoveLogicalChild", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
		if (method != null)
		{
			method.Invoke(parent, new object[1] { element });
		}
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		UnpinnedTray unpinnedTray = null;
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		if (DockSite == null)
		{
			return availableSize;
		}
		Size result = new Size(0.0, 0.0);
		if (x7f72cb59f44fe44c.x6ef6bd04351b4c9e != null)
		{
			double num = default;
			if ((uint)num < 0)
			{
				goto IL_0146;
			}
			if (((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Contains((UIElement)(object)x7f72cb59f44fe44c.x6ef6bd04351b4c9e))
			{
				((UIElement)x7f72cb59f44fe44c.x6ef6bd04351b4c9e).Measure(availableSize);
			}
		}
		((UIElement)xf585dd9abe5feca3).Measure(availableSize);
		unpinnedTray = DockSite.x3f9164416029b6fd(DockSide.Left);
		((UIElement)unpinnedTray).Measure(availableSize);
		double width = availableSize.Width;
		Size desiredSize = ((UIElement)unpinnedTray).DesiredSize;
		availableSize.Width = width - desiredSize.Width;
		double width2 = result.Width;
		Size desiredSize2 = ((UIElement)unpinnedTray).DesiredSize;
		result.Width = width2 + desiredSize2.Width;
		unpinnedTray = DockSite.x3f9164416029b6fd(DockSide.Right);
		((UIElement)unpinnedTray).Measure(availableSize);
		double width3 = availableSize.Width;
		Size desiredSize3 = ((UIElement)unpinnedTray).DesiredSize;
		availableSize.Width = width3 - desiredSize3.Width;
		double width4 = result.Width;
		Size desiredSize4 = ((UIElement)unpinnedTray).DesiredSize;
		result.Width = width4 + desiredSize4.Width;
		unpinnedTray = DockSite.x3f9164416029b6fd(DockSide.Top);
		((UIElement)unpinnedTray).Measure(availableSize);
		double height = availableSize.Height;
		Size desiredSize5 = ((UIElement)unpinnedTray).DesiredSize;
		availableSize.Height = height - desiredSize5.Height;
		double height2 = result.Height;
		Size desiredSize6 = ((UIElement)unpinnedTray).DesiredSize;
		result.Height = height2 + desiredSize6.Height;
		unpinnedTray = DockSite.x3f9164416029b6fd(DockSide.Bottom);
		((UIElement)unpinnedTray).Measure(availableSize);
		double height3 = availableSize.Height;
		Size desiredSize7 = ((UIElement)unpinnedTray).DesiredSize;
		availableSize.Height = height3 - desiredSize7.Height;
		double height4 = result.Height;
		Size desiredSize8 = ((UIElement)unpinnedTray).DesiredSize;
		result.Height = height4 + desiredSize8.Height;
		((UIElement)DockSite.x595bc0358158cf38(DockSide.Left)).Measure(availableSize);
		goto IL_0146;
		IL_0146:
		((UIElement)DockSite.x595bc0358158cf38(DockSide.Right)).Measure(availableSize);
		((UIElement)DockSite.x595bc0358158cf38(DockSide.Top)).Measure(availableSize);
		((UIElement)DockSite.x595bc0358158cf38(DockSide.Bottom)).Measure(availableSize);
		foreach (DockedSplitContainer item in x7f72cb59f44fe44c.xe8d20bb87729706c)
		{
			double num = item.ContentSize;
			((UIElement)x366d4cf7098f9c63[item]).Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			if (SplitContainer.x9706e4eb58b05ad7((UIElement)(object)item))
			{
				if (item.Dock == DockSide.Left || item.Dock == DockSide.Right)
				{
					((UIElement)item).Measure(new Size(num, availableSize.Height));
					double num2 = availableSize.Width - num;
					Size desiredSize9 = ((UIElement)x366d4cf7098f9c63[item]).DesiredSize;
					availableSize.Width = Math.Max(num2 - desiredSize9.Width, 0.0);
					double width5 = result.Width;
					double num3 = num;
					Size desiredSize10 = ((UIElement)x366d4cf7098f9c63[item]).DesiredSize;
					result.Width = width5 + (num3 + desiredSize10.Width);
				}
				else
				{
					((UIElement)item).Measure(new Size(availableSize.Width, num));
					double num4 = availableSize.Height - num;
					Size desiredSize11 = ((UIElement)x366d4cf7098f9c63[item]).DesiredSize;
					availableSize.Height = Math.Max(num4 - desiredSize11.Height, 0.0);
					double height5 = result.Height;
					double num5 = num;
					Size desiredSize12 = ((UIElement)x366d4cf7098f9c63[item]).DesiredSize;
					result.Height = height5 + (num5 + desiredSize12.Height);
				}
			}
		}
		if (DockSite.VisualContent != null)
		{
			DockSite.VisualContent.Measure(availableSize);
		}
		return result;
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		UnpinnedTray unpinnedTray = null;
		//IL_06ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0789: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0759: Unknown result type (might be due to invalid IL or missing references)
		//IL_0536: Unknown result type (might be due to invalid IL or missing references)
		//IL_0570: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0601: Unknown result type (might be due to invalid IL or missing references)
		//IL_0611: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_043f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_044d: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_049e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0631: Unknown result type (might be due to invalid IL or missing references)
		//IL_0636: Unknown result type (might be due to invalid IL or missing references)
		//IL_065d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0662: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_081b: Unknown result type (might be due to invalid IL or missing references)
		if (DockSite == null)
		{
			return base.ArrangeOverride(finalSize);
		}
		Rect val = new Rect(0.0, 0.0, finalSize.Width, finalSize.Height);
		if (x7f72cb59f44fe44c.x6ef6bd04351b4c9e != null)
		{
			unpinnedTray = null;
			double num = default;
			if (((uint)num & 0) != 0)
			{
				goto IL_07a0;
			}
			if (((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Contains((UIElement)(object)x7f72cb59f44fe44c.x6ef6bd04351b4c9e))
			{
				((UIElement)x7f72cb59f44fe44c.x6ef6bd04351b4c9e).Arrange(new Rect(0.0, 0.0, finalSize.Width, finalSize.Height));
			}
		}
		((UIElement)xf585dd9abe5feca3).Arrange(new Rect(0.0, 0.0, finalSize.Width, finalSize.Height));
		unpinnedTray = DockSite.x3f9164416029b6fd(DockSide.Left);
		goto IL_07a0;
		IL_07a0:
		UnpinnedTray unpinnedTray2 = unpinnedTray;
		double left = val.Left;
		double top = val.Top;
		Size desiredSize = ((UIElement)unpinnedTray).DesiredSize;
		((UIElement)unpinnedTray2).Arrange(new Rect(left, top, desiredSize.Width, val.Height));
		double x = val.X;
		Size desiredSize2 = ((UIElement)unpinnedTray).DesiredSize;
		val.X = x + desiredSize2.Width;
		double width = val.Width;
		Size desiredSize3 = ((UIElement)unpinnedTray).DesiredSize;
		val.Width = width - desiredSize3.Width;
		PopupWindowHost popupWindowHost = DockSite.x595bc0358158cf38(DockSide.Left);
		PopupWindowHost popupWindowHost2 = popupWindowHost;
		double left2 = val.Left;
		double top2 = val.Top;
		Size desiredSize4 = ((UIElement)popupWindowHost).DesiredSize;
		((UIElement)popupWindowHost2).Arrange(new Rect(left2, top2, desiredSize4.Width, val.Height));
		unpinnedTray = DockSite.x3f9164416029b6fd(DockSide.Right);
		UnpinnedTray unpinnedTray3 = unpinnedTray;
		double right = val.Right;
		Size desiredSize5 = ((UIElement)unpinnedTray).DesiredSize;
		double num2 = right - desiredSize5.Width;
		double top3 = val.Top;
		Size desiredSize6 = ((UIElement)unpinnedTray).DesiredSize;
		((UIElement)unpinnedTray3).Arrange(new Rect(num2, top3, desiredSize6.Width, val.Height));
		double width2 = val.Width;
		Size desiredSize7 = ((UIElement)unpinnedTray).DesiredSize;
		val.Width = width2 - desiredSize7.Width;
		popupWindowHost = DockSite.x595bc0358158cf38(DockSide.Right);
		PopupWindowHost popupWindowHost3 = popupWindowHost;
		double right2 = val.Right;
		Size desiredSize8 = ((UIElement)popupWindowHost).DesiredSize;
		double num3 = right2 - desiredSize8.Width;
		double top4 = val.Top;
		Size desiredSize9 = ((UIElement)popupWindowHost).DesiredSize;
		((UIElement)popupWindowHost3).Arrange(new Rect(num3, top4, desiredSize9.Width, val.Height));
		unpinnedTray = DockSite.x3f9164416029b6fd(DockSide.Top);
		UnpinnedTray unpinnedTray4 = unpinnedTray;
		double left3 = val.Left;
		double top5 = val.Top;
		double width3 = val.Width;
		Size desiredSize10 = ((UIElement)unpinnedTray).DesiredSize;
		((UIElement)unpinnedTray4).Arrange(new Rect(left3, top5, width3, desiredSize10.Height));
		double y = val.Y;
		Size desiredSize11 = ((UIElement)unpinnedTray).DesiredSize;
		val.Y = y + desiredSize11.Height;
		double height = val.Height;
		Size desiredSize12 = ((UIElement)unpinnedTray).DesiredSize;
		val.Height = height - desiredSize12.Height;
		popupWindowHost = DockSite.x595bc0358158cf38(DockSide.Top);
		PopupWindowHost popupWindowHost4 = popupWindowHost;
		double left4 = val.Left;
		double top6 = val.Top;
		double width4 = val.Width;
		Size desiredSize13 = ((UIElement)popupWindowHost).DesiredSize;
		((UIElement)popupWindowHost4).Arrange(new Rect(left4, top6, width4, desiredSize13.Height));
		unpinnedTray = DockSite.x3f9164416029b6fd(DockSide.Bottom);
		UnpinnedTray unpinnedTray5 = unpinnedTray;
		double left5 = val.Left;
		double bottom = val.Bottom;
		Size desiredSize14 = ((UIElement)unpinnedTray).DesiredSize;
		double num4 = bottom - desiredSize14.Height;
		double width5 = val.Width;
		Size desiredSize15 = ((UIElement)unpinnedTray).DesiredSize;
		((UIElement)unpinnedTray5).Arrange(new Rect(left5, num4, width5, desiredSize15.Height));
		double height2 = val.Height;
		Size desiredSize16 = ((UIElement)unpinnedTray).DesiredSize;
		val.Height = height2 - desiredSize16.Height;
		popupWindowHost = DockSite.x595bc0358158cf38(DockSide.Bottom);
		PopupWindowHost popupWindowHost5 = popupWindowHost;
		double left6 = val.Left;
		double bottom2 = val.Bottom;
		Size desiredSize17 = ((UIElement)popupWindowHost).DesiredSize;
		double num5 = bottom2 - desiredSize17.Height;
		double width6 = val.Width;
		Size desiredSize18 = ((UIElement)popupWindowHost).DesiredSize;
		((UIElement)popupWindowHost5).Arrange(new Rect(left6, num5, width6, desiredSize18.Height));
		using (IEnumerator<DockedSplitContainer> enumerator = x7f72cb59f44fe44c.xe8d20bb87729706c.GetEnumerator())
		{
			while (enumerator.MoveNext() ? true : false)
			{
				while (true)
				{
					DockedSplitContainer current = enumerator.Current;
					if (!SplitContainer.x9706e4eb58b05ad7((UIElement)(object)current))
					{
						((UIElement)current).Arrange(new Rect(0.0, 0.0, 0.0, 0.0));
						((UIElement)x366d4cf7098f9c63[current]).Arrange(new Rect(0.0, 0.0, 0.0, 0.0));
						if (0 == 0)
						{
							break;
						}
						goto IL_061b;
					}
					double num = current.ContentSize;
					switch (current.Dock)
					{
					case DockSide.Right:
					{
						((UIElement)current).Arrange(new Rect(val.Right - num, val.Top, num, val.Height));
						Splitter splitter2 = x366d4cf7098f9c63[current];
						double num9 = val.Right - num;
						Size desiredSize22 = ((UIElement)x366d4cf7098f9c63[current]).DesiredSize;
						double num10 = num9 - desiredSize22.Width;
						double top7 = val.Top;
						Size desiredSize23 = ((UIElement)x366d4cf7098f9c63[current]).DesiredSize;
						((UIElement)splitter2).Arrange(new Rect(num10, top7, desiredSize23.Width, val.Height));
						double width8 = val.Width;
						double num11 = num;
						Size desiredSize24 = ((UIElement)x366d4cf7098f9c63[current]).DesiredSize;
						val.Width = Math.Max(width8 - (num11 + desiredSize24.Width), 0.0);
						break;
					}
					case DockSide.Top:
					{
						((UIElement)current).Arrange(new Rect(val.Left, val.Top, val.Width, num));
						Splitter splitter = x366d4cf7098f9c63[current];
						double left7 = val.Left;
						double num6 = val.Top + num;
						double width7 = val.Width;
						Size desiredSize19 = ((UIElement)x366d4cf7098f9c63[current]).DesiredSize;
						((UIElement)splitter).Arrange(new Rect(left7, num6, width7, desiredSize19.Height));
						double y2 = val.Y;
						double num7 = num;
						Size desiredSize20 = ((UIElement)x366d4cf7098f9c63[current]).DesiredSize;
						val.Y = y2 + (num7 + desiredSize20.Height);
						double height3 = val.Height;
						double num8 = num;
						Size desiredSize21 = ((UIElement)x366d4cf7098f9c63[current]).DesiredSize;
						val.Height = Math.Max(height3 - (num8 + desiredSize21.Height), 0.0);
						break;
					}
					case DockSide.Bottom:
						goto IL_04c1;
					case DockSide.Left:
						goto IL_05b1;
					}
					break;
					IL_061b:
					double x2 = val.X;
					double num12 = num;
					Size desiredSize25 = ((UIElement)x366d4cf7098f9c63[current]).DesiredSize;
					val.X = x2 + (num12 + desiredSize25.Width);
					double width9 = val.Width;
					double num13 = num;
					Size desiredSize26 = ((UIElement)x366d4cf7098f9c63[current]).DesiredSize;
					val.Width = Math.Max(width9 - (num13 + desiredSize26.Width), 0.0);
					break;
					IL_04c1:
					((UIElement)current).Arrange(new Rect(val.Left, val.Bottom - num, val.Width, num));
					if ((uint)num - (uint)num >= 0)
					{
						if (0 == 0)
						{
							Splitter splitter3 = x366d4cf7098f9c63[current];
							double left8 = val.Left;
							double num14 = val.Bottom - num;
							Size desiredSize27 = ((UIElement)x366d4cf7098f9c63[current]).DesiredSize;
							double num15 = num14 - desiredSize27.Height;
							double width10 = val.Width;
							Size desiredSize28 = ((UIElement)x366d4cf7098f9c63[current]).DesiredSize;
							((UIElement)splitter3).Arrange(new Rect(left8, num15, width10, desiredSize28.Height));
							double height4 = val.Height;
							double num16 = num;
							Size desiredSize29 = ((UIElement)x366d4cf7098f9c63[current]).DesiredSize;
							val.Height = Math.Max(height4 - (num16 + desiredSize29.Height), 0.0);
							break;
						}
						goto end_IL_030f;
					}
					continue;
					IL_05b1:
					((UIElement)current).Arrange(new Rect(val.Left, val.Top, num, val.Height));
					Splitter splitter4 = x366d4cf7098f9c63[current];
					double num17 = val.Left + num;
					double top8 = val.Top;
					Size desiredSize30 = ((UIElement)x366d4cf7098f9c63[current]).DesiredSize;
					((UIElement)splitter4).Arrange(new Rect(num17, top8, desiredSize30.Width, val.Height));
					goto IL_061b;
				}
				continue;
				end_IL_030f:
				break;
			}
		}
		if (DockSite.VisualContent != null)
		{
			DockSite.VisualContent.Arrange(val);
		}
		x49d9206072fdc5a9 = val;
		return finalSize;
	}

	internal void x2718b7ae985b925a(DockedSplitContainer x32a48f2091f0f2d3)
	{
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add((UIElement)(object)x32a48f2091f0f2d3);
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add((UIElement)(object)x45cc785ccdf47120(x32a48f2091f0f2d3));
		x8223ac2ccd62f481(EventArgs.Empty);
	}

	internal void xa0146c9f1fe5c023(DockedSplitContainer x32a48f2091f0f2d3)
	{
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Remove((UIElement)(object)x366d4cf7098f9c63[x32a48f2091f0f2d3]);
		x366d4cf7098f9c63.Remove(x32a48f2091f0f2d3);
		x8223ac2ccd62f481(EventArgs.Empty);
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Remove((UIElement)(object)x32a48f2091f0f2d3);
	}

	private Splitter x45cc785ccdf47120(DockedSplitContainer x32a48f2091f0f2d3)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected Obj, but got Unknown
		Splitter splitter = new Splitter();
		((FrameworkElement)splitter).MinWidth = 4.0;
		((FrameworkElement)splitter).MinHeight = 4.0;
		((FrameworkElement)splitter).Tag = x32a48f2091f0f2d3;
		x366d4cf7098f9c63[x32a48f2091f0f2d3] = splitter;
		x37da1bf858a4c543(x32a48f2091f0f2d3);
		splitter.DragStarted += x4aaca2014021a6cf;
		splitter.DragDelta += x75772296601d4520;
		splitter.DragCompleted += x6b094947df39b386;
		return splitter;
	}

	internal void x37da1bf858a4c543(DockedSplitContainer x32a48f2091f0f2d3)
	{
		if (x32a48f2091f0f2d3.Dock == DockSide.Left || x32a48f2091f0f2d3.Dock == DockSide.Right)
		{
			((FrameworkElement)x366d4cf7098f9c63[x32a48f2091f0f2d3]).Cursor = Cursors.SizeWE;
		}
		else
		{
			((FrameworkElement)x366d4cf7098f9c63[x32a48f2091f0f2d3]).Cursor = Cursors.SizeNS;
		}
	}

	private void x6b094947df39b386(object xe0292b9ed559da7d, DragCompletedEventArgs xfbf34718e704c6bc)
	{
		xcbe3d3f6a70b0b8f = null;
	}

	private void x75772296601d4520(object xe0292b9ed559da7d, DragDeltaEventArgs xfbf34718e704c6bc)
	{
		if (xcbe3d3f6a70b0b8f != null)
		{
			bool flag = xcbe3d3f6a70b0b8f.xd301f1060b3751dc.Dock == DockSide.Left || xcbe3d3f6a70b0b8f.xd301f1060b3751dc.Dock == DockSide.Right;
			xcbe3d3f6a70b0b8f.xdd3e677401b20831 += (flag ? xfbf34718e704c6bc.HorizontalChange : xfbf34718e704c6bc.VerticalChange);
			double num = xcbe3d3f6a70b0b8f.xdd3e677401b20831;
			switch (xcbe3d3f6a70b0b8f.xd301f1060b3751dc.Dock)
			{
			case DockSide.Right:
				num = Math.Min(num, xcbe3d3f6a70b0b8f.xa448b10a5de85662 - 10.0);
				num = Math.Max(num, 0.0 - xcbe3d3f6a70b0b8f.x6562508ce3eb0efe.Width);
				num = 0.0 - num;
				break;
			case DockSide.Left:
				num = Math.Max(num, 10.0 - xcbe3d3f6a70b0b8f.xa448b10a5de85662);
				num = Math.Min(num, xcbe3d3f6a70b0b8f.x6562508ce3eb0efe.Width);
				break;
			case DockSide.Bottom:
				num = Math.Min(num, xcbe3d3f6a70b0b8f.xa448b10a5de85662 - 10.0);
				num = Math.Max(num, 0.0 - xcbe3d3f6a70b0b8f.x6562508ce3eb0efe.Height);
				num = 0.0 - num;
				break;
			case DockSide.Top:
				num = Math.Max(num, 10.0 - xcbe3d3f6a70b0b8f.xa448b10a5de85662);
				num = Math.Min(num, xcbe3d3f6a70b0b8f.x6562508ce3eb0efe.Height);
				break;
			}
			xcbe3d3f6a70b0b8f.xd301f1060b3751dc.ContentSize = xcbe3d3f6a70b0b8f.xa448b10a5de85662 + num;
		}
	}

	private void x4aaca2014021a6cf(object xe0292b9ed559da7d, DragStartedEventArgs xfbf34718e704c6bc)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		Splitter splitter = (Splitter)xe0292b9ed559da7d;
		xcbe3d3f6a70b0b8f = null;
		foreach (DockedSplitContainer item in DockSite.xe8d20bb87729706c)
		{
			if (x366d4cf7098f9c63[item] == splitter)
			{
				xcbe3d3f6a70b0b8f = new xf8b5f4a600fbe14f(item);
				xf8b5f4a600fbe14f xf8b5f4a600fbe14f2 = xcbe3d3f6a70b0b8f;
				Rect remainingClientBounds = RemainingClientBounds;
				double width = remainingClientBounds.Width;
				Rect remainingClientBounds2 = RemainingClientBounds;
				xf8b5f4a600fbe14f2.x6562508ce3eb0efe = new Size(width, remainingClientBounds2.Height);
			}
		}
	}
}
