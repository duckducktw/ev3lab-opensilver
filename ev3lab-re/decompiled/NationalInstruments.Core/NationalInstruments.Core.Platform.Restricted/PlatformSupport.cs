using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using NationalInstruments.Core.Restricted;

namespace NationalInstruments.Core.Platform.Restricted;

public static class PlatformSupport
{
	private class NiHyperlinkButton : HyperlinkButton
	{
		public void DoClick()
		{
			base.OnClick();
		}
	}

	private static UIPosition _mouseLeftButtonDownPosition;

	public static int DragTimeThreshold => 150;

	public static UIPosition MouseLeftButtonDownPosition
	{
		get
		{
			return _mouseLeftButtonDownPosition;
		}
		set
		{
			_mouseLeftButtonDownPosition = value;
			LeftButtonDownBeginTickCount = Environment.TickCount;
		}
	}

	public static int LeftButtonDownBeginTickCount { get; private set; }

	public static Rect GetVisualRect(UIElement element, FrameworkElement forWho)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		Point val = new Point(0.0, 0.0);
		Point val2 = new Point(forWho.ActualWidth, forWho.ActualHeight);
		GeneralTransform val3 = element.TransformToVisual((UIElement)(object)forWho);
		val = val3.Transform(val);
		val2 = val3.Transform(val2);
		return new Rect(val, val2);
	}

	public static Rect GetVisualBoundingRect(FrameworkElement element, FrameworkElement forWho)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Rect descendantBounds = element.GetDescendantBounds();
		if (forWho == null)
		{
			return descendantBounds;
		}
		try
		{
			GeneralTransform val = ((UIElement)element).TransformToVisual((UIElement)(object)forWho);
			return val.TransformBounds(descendantBounds);
		}
		catch (ArgumentException)
		{
			return descendantBounds;
		}
	}

	public static Rect GetVisualBoundingRectUnsafe(FrameworkElement element, FrameworkElement forWho)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		Rect descendantBounds = element.GetDescendantBounds();
		if (forWho == null)
		{
			return descendantBounds;
		}
		GeneralTransform val = ((UIElement)element).TransformToVisual((UIElement)(object)forWho);
		return val.TransformBounds(descendantBounds);
	}

	public static UIElement GetVisualAboveTarget(DependencyObject target)
	{
		while (target != null)
		{
			UIElement val = (UIElement)(object)((target is UIElement) ? target : null);
			if (val != null)
			{
				return val;
			}
			target = VisualTreeWalker.GetParent(target);
		}
		return null;
	}

	public static UIElement GetVisualAboveTargetObject(object target)
	{
		DependencyObject val = (DependencyObject)((target is DependencyObject) ? target : null);
		if (val != null)
		{
			return GetVisualAboveTarget(val);
		}
		return null;
	}

	public static bool Overlaps(this Rect rect, Rect other)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		rect.Intersect(other);
		if (rect != Rect.Empty && rect.Width != 0.0)
		{
			return rect.Height != 0.0;
		}
		return false;
	}

	public static void Reset()
	{
		MouseLeftButtonDownPosition = null;
	}

	public static bool UserStartedDrag(MouseEventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (UIHelpers.RootVisual == null)
		{
			return false;
		}
		return UserStartedDrag(new UIPosition(UIHelpers.RootVisual, e.GetPosition(UIHelpers.RootVisual)));
	}

	public static bool UserStartedDrag(UIPosition position)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (UIHelpers.RootVisual == null)
		{
			return false;
		}
		if (Mouse.LeftButton == MouseButtonState.Pressed && MouseLeftButtonDownPosition != null && Environment.TickCount - LeftButtonDownBeginTickCount >= DragTimeThreshold)
		{
			Point position2 = MouseLeftButtonDownPosition.GetPosition(UIHelpers.RootVisual);
			Point position3 = position.GetPosition(UIHelpers.RootVisual);
			if (Math.Abs(position2.X - position3.X) > SystemParameters.MinimumHorizontalDragDistance || Math.Abs(position2.Y - position3.Y) > SystemParameters.MinimumVerticalDragDistance)
			{
				return true;
			}
		}
		return false;
	}

	public static Rect GetDescendantBounds(this FrameworkElement element)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		double num = element.Width;
		double num2 = element.Height;
		if (double.IsNaN(num))
		{
			num = element.ActualWidth;
		}
		if (double.IsNaN(num2))
		{
			num2 = element.ActualHeight;
		}
		double minWidth = element.MinWidth;
		double minHeight = element.MinHeight;
		double maxWidth = element.MaxWidth;
		double maxHeight = element.MaxHeight;
		if (!double.IsNaN(maxWidth) && num > maxWidth)
		{
			num = maxWidth;
		}
		if (!double.IsNaN(maxHeight) && num2 > maxHeight)
		{
			num2 = maxHeight;
		}
		if (!double.IsNaN(minWidth) && num < minWidth)
		{
			num = minWidth;
		}
		if (!double.IsNaN(minHeight) && num2 < minHeight)
		{
			num2 = minHeight;
		}
		return new Rect(0.0, 0.0, num, num2);
	}

	public static GeneralTransform TransformToAncestor(this UIElement element, UIElement transformTo)
	{
		return element.TransformToVisual(transformTo);
	}

	public static GeneralTransform TransformToDescendant(this UIElement element, UIElement descendant)
	{
		return element.TransformToVisual(descendant);
	}

	public static Point TranslatePoint(this UIElement element, Point point, UIElement relativeTo)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			GeneralTransform val = element.TransformToVisual(relativeTo);
			return val.Transform(point);
		}
		catch (ArgumentException)
		{
			return new Point(0.0, 0.0);
		}
	}

	public static bool IsAncestorOf(this DependencyObject source, DependencyObject toTest)
	{
		if (toTest == source)
		{
			return false;
		}
		for (DependencyObject parent = VisualTreeWalker.GetParent(toTest); parent != null; parent = VisualTreeWalker.GetParent(parent))
		{
			if (parent == source)
			{
				return true;
			}
		}
		return false;
	}

	public static object FindResource(this FrameworkElement element, string name)
	{
		while (element != null)
		{
			if (element.Resources != null && element.Resources.Contains((object)name))
			{
				return element.Resources[(object)name];
			}
			DependencyObject parent = VisualTreeWalker.GetParent((DependencyObject)(object)element);
			element = (FrameworkElement)(object)((parent is FrameworkElement) ? parent : null);
		}
		if (Application.Current.Resources != null && Application.Current.Resources.Contains((object)name))
		{
			return Application.Current.Resources[(object)name];
		}
		return null;
	}

	public static object TryFindResource(this FrameworkElement element, string name)
	{
		while (element != null)
		{
			if (element.Resources != null && element.Resources.Contains((object)name))
			{
				return element.Resources[(object)name];
			}
			DependencyObject parent = VisualTreeWalker.GetParent((DependencyObject)(object)element);
			element = (FrameworkElement)(object)((parent is FrameworkElement) ? parent : null);
		}
		if (Application.Current.Resources != null && Application.Current.Resources.Contains((object)name))
		{
			return Application.Current.Resources[(object)name];
		}
		return null;
	}

	public static void Intersect(this Rect rect, Rect other)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (!rect.IntersectsWith(other))
		{
			rect = Rect.Empty;
			return;
		}
		double num = Math.Max(rect.Left, other.Left);
		double num2 = Math.Max(rect.Top, other.Top);
		rect.Width = Math.Max(Math.Min(rect.Right, other.Right) - num, 0.0);
		rect.Height = Math.Max(Math.Min(rect.Bottom, other.Bottom) - num2, 0.0);
		rect.X = num;
		rect.Y = num2;
	}

	public static bool IntersectsWith(this Rect rect, Rect other)
	{
		if (!(rect.Right < other.Left) && !(other.Right < rect.Left))
		{
			if (!(rect.Bottom < other.Top))
			{
				return !(other.Bottom < rect.Top);
			}
			return false;
		}
		return false;
	}

	public static bool Contains(this Rect rect, Rect innerRect)
	{
		if (rect.Top <= innerRect.Top && rect.Left <= innerRect.Left && rect.Right >= innerRect.Right)
		{
			return rect.Bottom >= innerRect.Bottom;
		}
		return false;
	}

	public static void SetFocusable(this UIElement element, bool focusable)
	{
		Control val = (Control)(object)((element is Control) ? element : null);
		if (val != null)
		{
			val.IsTabStop = focusable;
		}
	}

	public static void PlatformBeginInvokeBackground(this Dispatcher dispatcher, Action action)
	{
		dispatcher.BeginInvoke(action);
	}

	public static void NavigateToUri(Uri uri)
	{
		if (uri == null)
		{
			throw new ArgumentNullException("uri");
		}
		NiHyperlinkButton niHyperlinkButton = new NiHyperlinkButton();
		((HyperlinkButton)niHyperlinkButton).NavigateUri = uri;
		((HyperlinkButton)niHyperlinkButton).TargetName = "_blank";
		niHyperlinkButton.DoClick();
	}
}
