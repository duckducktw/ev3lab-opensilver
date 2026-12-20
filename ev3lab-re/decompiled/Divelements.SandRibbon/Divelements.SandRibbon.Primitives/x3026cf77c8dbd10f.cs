using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using Divelements.Util;

namespace Divelements.SandRibbon.Primitives;

internal class x3026cf77c8dbd10f : Panel
{
	private static Popup xa9f2ffa436e4e5c2;

	private static Grid xb1ef4feef0e68134;

	private static x3026cf77c8dbd10f xe61035ca8516ac6d;

	private Size xf4eeb2fca5300804 = Size.Empty;

	private Rect xaa9819f64e93a89a
	{
		get
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			Size renderSize = Application.Current.RootVisual.RenderSize;
			double width = renderSize.Width;
			Size renderSize2 = Application.Current.RootVisual.RenderSize;
			return new Rect(0.0, 0.0, width, renderSize2.Height);
		}
	}

	static x3026cf77c8dbd10f()
	{
	}

	private x3026cf77c8dbd10f()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		((Panel)this).Background = (Brush)new SolidColorBrush(Colors.Transparent);
		((FrameworkElement)this).LayoutUpdated += x8e4bf61d492eb1c8;
	}

	private static bool x834cac0f3c210953()
	{
		return true;
	}

	public static bool x29dac1462d96b7d3()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected Obj, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (xb1ef4feef0e68134 == null)
		{
			if (x834cac0f3c210953())
			{
				Grid x4bbc2c453c = new Grid();
				if (xa4ad26c01345312a.xd882b4e118d5eb7d((FrameworkElement)(object)x4bbc2c453c, 99))
				{
					xb1ef4feef0e68134 = x4bbc2c453c;
				}
				else
				{
					string text = "Warning: SandRibbon popups require that the top-level element within your root UserControl is a Grid. You are seeing this message because a grid could not be found. This means that SandRibbon popups will not work.";
					MessageBox.Show(text);
				}
			}
			else
			{
				Grid child = new Grid();
				xa9f2ffa436e4e5c2 = new Popup();
				xa9f2ffa436e4e5c2.Child = (UIElement)(object)child;
				xb1ef4feef0e68134 = child;
			}
		}
		return xb1ef4feef0e68134 != null;
	}

	public static x3026cf77c8dbd10f x84f23099a9f15d6e()
	{
		if (!x29dac1462d96b7d3())
		{
			throw new InvalidOperationException();
		}
		x3026cf77c8dbd10f x3026cf77c8dbd10f2 = new x3026cf77c8dbd10f();
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)xb1ef4feef0e68134).Children).Add((UIElement)(object)x3026cf77c8dbd10f2);
		if (!x834cac0f3c210953())
		{
			xa9f2ffa436e4e5c2.IsOpen = true;
		}
		return x3026cf77c8dbd10f2;
	}

	public static void x3e1727a106f358eb(x3026cf77c8dbd10f xea0c61d00e6a0cc3, bool x225aac3187b6dc21)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected Obj, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected Obj, but got Unknown
		if (!x29dac1462d96b7d3())
		{
			throw new InvalidOperationException();
		}
		if ((object)((FrameworkElement)xea0c61d00e6a0cc3).Parent != xb1ef4feef0e68134)
		{
			throw new InvalidOperationException();
		}
		if (x225aac3187b6dc21)
		{
			xe61035ca8516ac6d = xea0c61d00e6a0cc3;
			((UIElement)xea0c61d00e6a0cc3).IsHitTestVisible = false;
			Storyboard val = new Storyboard();
			((Timeline)val).Completed += x6afb7fa5141e0aab;
			DoubleAnimation val2 = new DoubleAnimation();
			val2.To = 0.0;
			((Timeline)val2).Duration = new Duration(TimeSpan.FromMilliseconds(200.0));
			Storyboard.SetTarget((Timeline)(object)val2, (DependencyObject)(object)xea0c61d00e6a0cc3);
			Storyboard.SetTargetProperty((Timeline)(object)val2, new PropertyPath(UIElement.OpacityProperty));
			((PresentationFrameworkCollection<Timeline>)(object)val.Children).Add((Timeline)(object)val2);
			val.Begin();
			return;
		}
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)xb1ef4feef0e68134).Children).Remove((UIElement)(object)xea0c61d00e6a0cc3);
		xe61035ca8516ac6d = null;
		if (((PresentationFrameworkCollection<UIElement>)(object)((Panel)xb1ef4feef0e68134).Children).Count == 0)
		{
			((UIElement)xb1ef4feef0e68134).UpdateLayout();
			if (!x834cac0f3c210953())
			{
				xa9f2ffa436e4e5c2.IsOpen = false;
			}
		}
	}

	private static void x6afb7fa5141e0aab(object xe0292b9ed559da7d, EventArgs xfbf34718e704c6bc)
	{
		x0b41aec5f81e0501();
	}

	internal static void x0b41aec5f81e0501()
	{
		if (xe61035ca8516ac6d != null)
		{
			x870fd9e9e2051cb5.x9834ddb0e0bd5996.xa3d67626f8dfea9e(x225aac3187b6dc21: false);
		}
	}

	private void x8e4bf61d492eb1c8(object xe0292b9ed559da7d, EventArgs xfbf34718e704c6bc)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (((FrameworkElement)this).Parent != null && ((UIElement)this).RenderSize != xf4eeb2fca5300804)
		{
			bool isEmpty = xf4eeb2fca5300804.IsEmpty;
			xf4eeb2fca5300804 = ((UIElement)this).RenderSize;
			if (!isEmpty && x870fd9e9e2051cb5.x9834ddb0e0bd5996.x8c84b6fad60c11f5)
			{
				x870fd9e9e2051cb5.x9834ddb0e0bd5996.xa3d67626f8dfea9e(x225aac3187b6dc21: true);
			}
		}
	}

	public static bool xec431804a61c0c05(UIElement x65bb1537d51f4cd7)
	{
		try
		{
			object focusedElement = FocusManager.GetFocusedElement();
			UIElement val = (UIElement)((focusedElement is UIElement) ? focusedElement : null);
			while (val != null)
			{
				if (val == x65bb1537d51f4cd7)
				{
					return true;
				}
				FrameworkElement val2 = (FrameworkElement)(object)((val is FrameworkElement) ? val : null);
				if (val2 != null)
				{
					DependencyObject parent = val2.Parent;
					Popup val3 = (Popup)(object)((parent is Popup) ? parent : null);
					if (val3 != null)
					{
						DependencyObject parent2 = VisualTreeHelper.GetParent((DependencyObject)(object)val3);
						val = (UIElement)(object)((parent2 is UIElement) ? parent2 : null);
					}
				}
				DependencyObject parent3 = VisualTreeHelper.GetParent((DependencyObject)(object)val);
				val = (UIElement)(object)((parent3 is UIElement) ? parent3 : null);
			}
		}
		catch (InvalidOperationException)
		{
			return false;
		}
		return false;
	}

	public static Control xe168d5971a933ae9(UIElement xbd6c57990a2e9312)
	{
		return xe168d5971a933ae9(xbd6c57990a2e9312, xf2aa6a83af71384e: true);
	}

	public static Control xe168d5971a933ae9(UIElement xbd6c57990a2e9312, bool xf2aa6a83af71384e)
	{
		if (xf2aa6a83af71384e)
		{
			Control val = (Control)(object)((xbd6c57990a2e9312 is Control) ? xbd6c57990a2e9312 : null);
			if (val != null && val.IsTabStop)
			{
				return val;
			}
		}
		for (int i = 0; i < VisualTreeHelper.GetChildrenCount((DependencyObject)(object)xbd6c57990a2e9312); i++)
		{
			DependencyObject child = VisualTreeHelper.GetChild((DependencyObject)(object)xbd6c57990a2e9312, i);
			UIElement val2 = (UIElement)(object)((child is UIElement) ? child : null);
			if (val2 != null)
			{
				Control val3 = xe168d5971a933ae9(val2);
				if (val3 != null)
				{
					return val3;
				}
			}
		}
		return null;
	}

	internal static Rect x6e734884626573eb(Rect x5f6f26c9d18a9abf, Rect x7d27b8ae118b88e0, Size xe0fd761af10d10b8, xb7f2291f91189b00 x68b3383e4808a3c6)
	{
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		Rect result;
		switch (x68b3383e4808a3c6)
		{
		default:
			result = ((!(x5f6f26c9d18a9abf.Bottom - x7d27b8ae118b88e0.Bottom > xe0fd761af10d10b8.Height)) ? new Rect(x7d27b8ae118b88e0.Left, x7d27b8ae118b88e0.Top - xe0fd761af10d10b8.Height, xe0fd761af10d10b8.Width, xe0fd761af10d10b8.Height) : new Rect(x7d27b8ae118b88e0.Left, x7d27b8ae118b88e0.Bottom, xe0fd761af10d10b8.Width, xe0fd761af10d10b8.Height));
			if (result.Right > x5f6f26c9d18a9abf.Right)
			{
				result.X = x5f6f26c9d18a9abf.Right - xe0fd761af10d10b8.Width;
			}
			result.X = Math.Max(result.X, 0.0);
			break;
		case xb7f2291f91189b00.xd5f2f8fda634e536:
			result = ((!(x5f6f26c9d18a9abf.Right - x7d27b8ae118b88e0.Right > xe0fd761af10d10b8.Width)) ? new Rect(x7d27b8ae118b88e0.Left - xe0fd761af10d10b8.Width, x7d27b8ae118b88e0.Top, xe0fd761af10d10b8.Width, xe0fd761af10d10b8.Height) : new Rect(x7d27b8ae118b88e0.Right, x7d27b8ae118b88e0.Top, xe0fd761af10d10b8.Width, xe0fd761af10d10b8.Height));
			result.X = Math.Max(result.X, 0.0);
			if (result.Bottom > x5f6f26c9d18a9abf.Bottom)
			{
				result.Y = x5f6f26c9d18a9abf.Bottom - xe0fd761af10d10b8.Height;
			}
			result.Y = Math.Max(result.Y, 0.0);
			break;
		}
		return result;
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		foreach (RibbonPopup item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			Rect x7d27b8ae118b88e = new Rect(0.0, 0.0, 0.0, 0.0);
			if (item.x7f6185ee21056a36 != null)
			{
				Point val = new Point(0.0, 0.0);
				try
				{
					val = ((UIElement)item.x7f6185ee21056a36).TransformToVisual((UIElement)(object)xb1ef4feef0e68134).Transform(new Point(0.0, 0.0));
				}
				catch
				{
				}
				x7d27b8ae118b88e = new Rect(val, ((UIElement)item.x7f6185ee21056a36).RenderSize);
			}
			if (item is ContextPopup contextPopup)
			{
				GeneralTransform val2 = ((UIElement)item.x7f6185ee21056a36).TransformToVisual((UIElement)(object)xb1ef4feef0e68134);
				Rect xf044703fa4c0be8e = contextPopup.xf044703fa4c0be8e;
				double x = xf044703fa4c0be8e.X;
				Rect xf044703fa4c0be8e2 = contextPopup.xf044703fa4c0be8e;
				Point val3 = val2.Transform(new Point(x, xf044703fa4c0be8e2.Y));
				Rect xf044703fa4c0be8e3 = contextPopup.xf044703fa4c0be8e;
				double width = xf044703fa4c0be8e3.Width;
				Rect xf044703fa4c0be8e4 = contextPopup.xf044703fa4c0be8e;
				x7d27b8ae118b88e = new Rect(val3, new Size(width, xf044703fa4c0be8e4.Height));
			}
			Rect val4;
			if (item.x7f6185ee21056a36 is ICustomPopupPlacement customPopupPlacement)
			{
				val4 = customPopupPlacement.CalculatePlacementRect(item, Application.Current.RootVisual, ((UIElement)item).DesiredSize);
			}
			else
			{
				val4 = ((!x25f1f02222918437(item, out var x63d45707a656938d)) ? x6e734884626573eb(xaa9819f64e93a89a, x7d27b8ae118b88e, ((UIElement)item).DesiredSize, item.x0fafce58eb0494ae) : new Rect(x63d45707a656938d.TransformToVisual((UIElement)(object)xb1ef4feef0e68134).Transform(new Point(0.0, 0.0)), x63d45707a656938d.RenderSize));
			}
			((UIElement)item).Arrange(val4);
		}
		return finalSize;
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		Size renderSize = Application.Current.RootVisual.RenderSize;
		double width = renderSize.Width;
		Size renderSize2 = Application.Current.RootVisual.RenderSize;
		availableSize = new Size(width, renderSize2.Height);
		foreach (RibbonPopup item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			((UIElement)item).Measure(x2740f3e3258b9255(item, availableSize));
		}
		return new Size(0.0, 0.0);
	}

	private bool x25f1f02222918437(RibbonPopup xd70b090e3181abff, out UIElement x63d45707a656938d)
	{
		if (xd70b090e3181abff.x7f6185ee21056a36 is MenuItem && xd70b090e3181abff.x65c1261f23c205b0() is ApplicationPopup applicationPopup)
		{
			x63d45707a656938d = applicationPopup.xce2b5066893d7744();
			if (x63d45707a656938d != null)
			{
				return true;
			}
		}
		x63d45707a656938d = null;
		return false;
	}

	private Size x2740f3e3258b9255(RibbonPopup xd70b090e3181abff, Size x18b87adef294fb7c)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (x25f1f02222918437(xd70b090e3181abff, out var x63d45707a656938d) && x63d45707a656938d != null)
		{
			return x63d45707a656938d.RenderSize;
		}
		return x18b87adef294fb7c;
	}
}
