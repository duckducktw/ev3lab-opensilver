using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Microsoft.Silverlight.Testing.Controls;

internal static class ScrollExtensions
{
	private const double LineChange = 16.0;

	private static void ScrollByVerticalOffset(ScrollViewer viewer, double offset)
	{
		offset += viewer.VerticalOffset;
		offset = Math.Max(Math.Min(offset, viewer.ExtentHeight), 0.0);
		viewer.ScrollToVerticalOffset(offset);
	}

	private static void ScrollByHorizontalOffset(ScrollViewer viewer, double offset)
	{
		offset += viewer.HorizontalOffset;
		offset = Math.Max(Math.Min(offset, viewer.ExtentWidth), 0.0);
		viewer.ScrollToHorizontalOffset(offset);
	}

	public static void LineUp(this ScrollViewer viewer)
	{
		ScrollByVerticalOffset(viewer, -16.0);
	}

	public static void LineDown(this ScrollViewer viewer)
	{
		ScrollByVerticalOffset(viewer, 16.0);
	}

	public static void LineLeft(this ScrollViewer viewer)
	{
		ScrollByHorizontalOffset(viewer, -16.0);
	}

	public static void LineRight(this ScrollViewer viewer)
	{
		ScrollByHorizontalOffset(viewer, 16.0);
	}

	public static void PageUp(this ScrollViewer viewer)
	{
		ScrollByVerticalOffset(viewer, 0.0 - viewer.ViewportHeight);
	}

	public static void PageDown(this ScrollViewer viewer)
	{
		ScrollByVerticalOffset(viewer, viewer.ViewportHeight);
	}

	public static void PageLeft(this ScrollViewer viewer)
	{
		ScrollByHorizontalOffset(viewer, 0.0 - viewer.ViewportWidth);
	}

	public static void PageRight(this ScrollViewer viewer)
	{
		ScrollByHorizontalOffset(viewer, viewer.ViewportWidth);
	}

	public static void ScrollToTop(this ScrollViewer viewer)
	{
		viewer.ScrollToVerticalOffset(0.0);
	}

	public static void ScrollToBottom(this ScrollViewer viewer)
	{
		viewer.ScrollToVerticalOffset(viewer.ExtentHeight);
	}

	public static void GetTopAndBottom(this FrameworkElement element, FrameworkElement parent, out double top, out double bottom)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		GeneralTransform val = ((UIElement)element).TransformToVisual((UIElement)(object)parent);
		Point val2 = val.Transform(new Point(0.0, 0.0));
		top = val2.Y;
		Point val3 = val.Transform(new Point(0.0, element.ActualHeight));
		bottom = val3.Y;
	}
}
