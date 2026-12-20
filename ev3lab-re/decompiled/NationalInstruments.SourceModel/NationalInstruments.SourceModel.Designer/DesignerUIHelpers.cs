using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.SilverlightSupport;

namespace NationalInstruments.SourceModel.Designer;

public static class DesignerUIHelpers
{
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "e", Justification = "TODO")]
	public static void SetHandled(this MouseEventArgs e, bool handled)
	{
		DesigntimeCanvas.MouseEventHandled = handled;
	}

	public static void InvalidateVisual(this UIElement element)
	{
		element.InvalidateArrange();
	}

	public static bool PlatformCaptureMouse(this UIElement element)
	{
		bool flag = DesigntimeCanvas.GetDesigntimeCanvas((DependencyObject)(object)element)?.SetCapture(element) ?? element.CaptureMouse();
		if (flag)
		{
			// Mouse.Captured = element;  // OpenSilver Mouse is read-only
		}
		return flag;
	}

	public static void PlatformReleaseMouseCapture(this UIElement element)
	{
		DesigntimeCanvas designtimeCanvas = DesigntimeCanvas.GetDesigntimeCanvas((DependencyObject)(object)element);
		if (designtimeCanvas != null)
		{
			designtimeCanvas.ReleaseCapture(element);
		}
		else
		{
			element.ReleaseMouseCapture();
		}
		// Mouse.Captured = null;  // OpenSilver Mouse is read-only
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "element", Justification = "TODO")]
	public static void PlatformRecordMouseEvent(this FrameworkElement element, MouseEventArgs e)
	{
		MouseHelper.ActiveMouseEvent = e;
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "TODO - I don't know why this has to be this way")]
	public static void InvalidateVisual(this FrameworkElement element)
	{
		((UIElement)element).InvalidateMeasure();
		((UIElement)element).InvalidateArrange();
	}

	public static void SetForceCursor(this FrameworkElement source, bool force)
	{
		DesigntimeCanvas.GetDesigntimeCanvas((DependencyObject)(object)source)?.DoSetForceCursor(source, force);
	}

	public static void PlatformFocus(this UIElement target)
	{
		DesigntimeCanvas.GetDesigntimeCanvas((DependencyObject)(object)target)?.CaptureFocus(target);
	}

	public static object GetOriginalSource(this RoutedEventArgs args)
	{
		if (args is RoutedUIEventArgs e)
		{
			return e.Source;
		}
		if (args is NationalInstruments.Core.Platform.Restricted.DragEventArgs e2)
		{
			return e2.Source;
		}
		if (DesigntimeCanvas.OriginalSource != null)
		{
			return DesigntimeCanvas.OriginalSource;
		}
		return args.OriginalSource;
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM007:DoNotThrowExceptionsDirectly", Justification = "TODO")]
	public static void HitTest(DependencyObject reference, HitTestFilterCallback filterCallback, HitTestResultCallback resultCallback, HitTestParameters hitTestParameters)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if (resultCallback == null)
		{
			throw new ArgumentNullException("resultCallback");
		}
		if (hitTestParameters == null)
		{
			throw new ArgumentNullException("hitTestParameters");
		}
		PointHitTestParameters pointHitTestParameters = hitTestParameters as PointHitTestParameters;
		RectHitTestParameters rectHitTestParameters = hitTestParameters as RectHitTestParameters;
		if (pointHitTestParameters == null && rectHitTestParameters == null)
		{
			throw new ArgumentException("Invalid Parameters Type, must be PointHitTestParameters or RectHitTestParameters", "hitTestParameters");
		}
		UIElement rootVisual = Application.Current.RootVisual;
		UIElement val = (UIElement)(object)((reference is UIElement) ? reference : null);
		HitTestResult hitTestResult = new HitTestResult();
		IEnumerable<UIElement> enumerable;
		try
		{
			GeneralTransform val2 = val.TransformToVisual(rootVisual);
			if (pointHitTestParameters != null)
			{
				Point hitPoint = pointHitTestParameters.HitPoint;
				Point val3 = val2.Transform(hitPoint);
				enumerable = VisualTreeHelper.FindElementsInHostCoordinates(val3, (UIElement)(object)((reference is UIElement) ? reference : null));
			}
			else
			{
				Rect hitRect = rectHitTestParameters.HitRect;
				Rect val4 = val2.TransformBounds(hitRect);
				// OpenSilver port: VisualTreeHelper.FindElementsInHostCoordinates(Rect, UIElement) is [NotImplemented] and returns empty.
				enumerable = FindElementsInHostRect(val4, val, rootVisual);
			}
		}
		catch (ArgumentException)
		{
			return;
		}
		foreach (UIElement item in enumerable)
		{
			if ((object)item == reference)
			{
				hitTestResult.VisualHit = (DependencyObject)(object)item;
				HitTestResultBehavior hitTestResultBehavior = resultCallback(hitTestResult);
				HitTestResultBehavior hitTestResultBehavior2 = hitTestResultBehavior;
				if (hitTestResultBehavior2 != HitTestResultBehavior.Stop)
				{
				}
				break;
			}
			bool flag = false;
			if (filterCallback != null)
			{
				switch (filterCallback((DependencyObject)(object)item))
				{
				case HitTestFilterBehavior.Stop:
					return;
				case HitTestFilterBehavior.ContinueSkipSelf:
					flag = true;
					break;
				case HitTestFilterBehavior.ContinueSkipSelfAndChildren:
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				hitTestResult.VisualHit = (DependencyObject)(object)item;
				if (resultCallback(hitTestResult) == HitTestResultBehavior.Stop)
				{
					break;
				}
			}
		}
	}

	// OpenSilver port: visual-tree rect intersection fallback for VisualTreeHelper.FindElementsInHostCoordinates(Rect, UIElement)
	private static List<UIElement> FindElementsInHostRect(Rect hostRect, UIElement subtree, UIElement rootVisual)
	{
		List<UIElement> result = new List<UIElement>();
		if (subtree == null || rootVisual == null)
		{
			return result;
		}
		CollectIntersectingElements(subtree, hostRect, rootVisual, result);
		return result;
	}

	private static void CollectIntersectingElements(UIElement element, Rect hostRect, UIElement rootVisual, List<UIElement> result)
	{
		if (element == null || element.Visibility != Visibility.Visible || !element.IsHitTestVisible)
		{
			return;
		}
		int childCount = VisualTreeHelper.GetChildrenCount((DependencyObject)(object)element);
		for (int i = childCount - 1; i >= 0; i--)
		{
			if (VisualTreeHelper.GetChild((DependencyObject)(object)element, i) is UIElement child)
			{
				CollectIntersectingElements(child, hostRect, rootVisual, result);
			}
		}
		if (element is FrameworkElement fe && fe.ActualWidth > 0.0 && fe.ActualHeight > 0.0)
		{
			try
			{
				GeneralTransform t = element.TransformToVisual(rootVisual);
				Rect bounds = t.TransformBounds(new Rect(0.0, 0.0, fe.ActualWidth, fe.ActualHeight));
				if (bounds.Left <= hostRect.Right && bounds.Right >= hostRect.Left && bounds.Top <= hostRect.Bottom && bounds.Bottom >= hostRect.Top)
				{
					result.Add(element);
				}
			}
			catch
			{
			}
		}
	}
}
