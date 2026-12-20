using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.Core.Restricted;

namespace NationalInstruments.Core;

public static class UIHelpers
{
	public const int FrameRateTimerInterval = 15;

	public static readonly TimeSpan FrameRateTimerSpan = TimeSpan.FromMilliseconds(15.0);

	public static readonly DependencyProperty HitTestOverlayProperty = DependencyProperty.RegisterAttached("HitTestOverlay", typeof(bool), typeof(UIHelpers), new PropertyMetadata((object)false, (PropertyChangedCallback)null));

	public static readonly DependencyProperty ClipToBoundsProperty = DependencyProperty.RegisterAttached("ClipToBounds", typeof(bool), typeof(UIHelpers), new PropertyMetadata((object)false, (PropertyChangedCallback)OnClipToBoundsPropertyChanged));

	public static readonly DependencyProperty ClipToBoundsRadiusXProperty = DependencyProperty.RegisterAttached("ClipToBoundsRadiusX", typeof(double), typeof(UIHelpers), new PropertyMetadata((object)0.0, (PropertyChangedCallback)OnClipToBoundsRadiusXPropertyChanged));

	public static readonly DependencyProperty ClipToBoundsRadiusYProperty = DependencyProperty.RegisterAttached("ClipToBoundsRadiusY", typeof(double), typeof(UIHelpers), new PropertyMetadata((object)0.0, (PropertyChangedCallback)OnClipToBoundsRadiusYPropertyChanged));

	private static Rect _invalidRect = new Rect(double.NegativeInfinity, double.NegativeInfinity, double.PositiveInfinity, double.PositiveInfinity);

	public static bool HasRootVisual
	{
		get
		{
			if (Application.Current != null)
			{
				return RootVisual != null;
			}
			return false;
		}
	}

	public static UIElement RootVisual => Application.Current.RootVisual;

	public static void Clear(this AdornerLayer layer, UIElement element)
	{
		if (element == null)
		{
			return;
		}
		Adorner[] adorners = layer.GetAdorners(element);
		if (adorners != null)
		{
			Adorner[] array = adorners;
			foreach (Adorner adorner in array)
			{
				layer.Remove(adorner);
			}
		}
	}

	public static T VisualAncestorWithType<T>(DependencyObject element, bool considerSelf) where T : UIElement
	{
		if (!considerSelf && element != null)
		{
			element = VisualTreeWalker.GetParent(element);
		}
		while (element != null)
		{
			T val = (T)(object)((element is T) ? element : null);
			if (val != null)
			{
				return val;
			}
			element = VisualTreeWalker.GetParent(element);
		}
		return default;
	}

	public static T GetParentOfType<T>(DependencyObject toTest, DependencyObject topElement) where T : class
	{
		DependencyObject val = toTest;
		T val2 = null;
		while (val != null && val != topElement)
		{
			val2 = val as T;
			if (val2 != null)
			{
				break;
			}
			val = VisualTreeWalker.GetParent(val);
		}
		return val2;
	}

	public static IEnumerable<T> GetParentsOfType<T>(DependencyObject toTest, DependencyObject topElement) where T : class
	{
		DependencyObject val = toTest;
		List<T> list = new List<T>();
		while (val != null && val != topElement)
		{
			if (val is T item)
			{
				list.Add(item);
			}
			val = VisualTreeWalker.GetParent(val);
		}
		return list;
	}

	public static IEnumerable<DependencyObject> GetChildren(DependencyObject obj)
	{
		List<DependencyObject> list = new List<DependencyObject>();
		for (int i = 0; i < VisualTreeHelper.GetChildrenCount(obj); i++)
		{
			list.Add(VisualTreeHelper.GetChild(obj, i));
		}
		return list;
	}

	public static bool IsRooted(DependencyObject test)
	{
		if (((DependencyObject)(object)Application.Current.RootVisual).IsAncestorOf(test))
		{
			return true;
		}
		return false;
	}

	public static bool GetHitTestOverlay(DependencyObject depObj)
	{
		return (bool)depObj.GetValue(HitTestOverlayProperty);
	}

	public static void SetHitTestOverlay(DependencyObject depObj, bool hitTestOverlay)
	{
		depObj.SetValue(HitTestOverlayProperty, (object)hitTestOverlay);
	}

	public static bool GetClipToBounds(DependencyObject depObj)
	{
		return (bool)depObj.GetValue(ClipToBoundsProperty);
	}

	public static void SetClipToBounds(DependencyObject depObj, bool clipToBounds)
	{
		depObj.SetValue(ClipToBoundsProperty, (object)clipToBounds);
	}

	private static void OnClipToBoundsPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		FrameworkElement val = (FrameworkElement)(object)((d is FrameworkElement) ? d : null);
		if (val != null)
		{
			ClipToBounds(val);
			val.Loaded += Clipped_Loaded;
			val.SizeChanged += Clipped_SizeChanged;
		}
	}

	public static double GetClipToBoundsRadiusX(DependencyObject depObj)
	{
		return (double)depObj.GetValue(ClipToBoundsRadiusXProperty);
	}

	public static void SetClipToBoundsRadiusX(DependencyObject depObj, double clipToBoundsRadiusX)
	{
		depObj.SetValue(ClipToBoundsRadiusXProperty, (object)clipToBoundsRadiusX);
	}

	private static void OnClipToBoundsRadiusXPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		FrameworkElement val = (FrameworkElement)(object)((d is FrameworkElement) ? d : null);
		if (val != null)
		{
			ClipToBounds(val);
		}
	}

	public static double GetClipToBoundsRadiusY(DependencyObject depObj)
	{
		return (double)depObj.GetValue(ClipToBoundsRadiusYProperty);
	}

	public static void SetClipToBoundsRadiusY(DependencyObject depObj, double clipToBoundsRadiusY)
	{
		depObj.SetValue(ClipToBoundsRadiusYProperty, (object)clipToBoundsRadiusY);
	}

	private static void OnClipToBoundsRadiusYPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		FrameworkElement val = (FrameworkElement)(object)((d is FrameworkElement) ? d : null);
		if (val != null)
		{
			ClipToBounds(val);
		}
	}

	private static void ClipToBounds(FrameworkElement fe)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (GetClipToBounds((DependencyObject)(object)fe))
		{
			RectangleGeometry val = new RectangleGeometry();
			val.Rect = new Rect(0.0, 0.0, fe.ActualWidth, fe.ActualHeight);
			val.RadiusX = GetClipToBoundsRadiusX((DependencyObject)(object)fe);
			val.RadiusY = GetClipToBoundsRadiusY((DependencyObject)(object)fe);
			((UIElement)fe).Clip = (Geometry)(object)val;
		}
		else
		{
			((UIElement)fe).Clip = null;
		}
	}

	private static void Clipped_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		ClipToBounds((FrameworkElement)((sender is FrameworkElement) ? sender : null));
	}

	private static void Clipped_Loaded(object sender, RoutedEventArgs e)
	{
		ClipToBounds((FrameworkElement)((sender is FrameworkElement) ? sender : null));
	}

	public static T FindVisualChild<T>(DependencyObject parentObject) where T : DependencyObject
	{
		if (parentObject != null)
		{
			int childrenCount = VisualTreeHelper.GetChildrenCount(parentObject);
			for (int i = 0; i < childrenCount; i++)
			{
				DependencyObject child = VisualTreeHelper.GetChild(parentObject, i);
				T val = (T)(object)((child is T) ? child : null);
				if (val != null)
				{
					return val;
				}
				val = FindVisualChild<T>(child);
				if (val != null)
				{
					return val;
				}
			}
		}
		return default;
	}

	private static Rect GetPathBounds(Path path)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((Shape)path).Stretch != 0 && !double.IsNaN(((FrameworkElement)path).ActualHeight) && !double.IsNaN(((FrameworkElement)path).ActualHeight) && ((FrameworkElement)path).ActualWidth != 0.0 && ((FrameworkElement)path).ActualHeight != 0.0)
		{
			return new Rect(0.0, 0.0, ((FrameworkElement)path).ActualWidth, ((FrameworkElement)path).ActualHeight);
		}
		Geometry data = path.Data;
		PathGeometry val = (PathGeometry)(object)((data is PathGeometry) ? data : null);
		if (val != null)
		{
			return ((Geometry)val).Bounds;
		}
		return new Rect(0.0, 0.0, 0.0, 0.0);
	}

	public static Rect GetVisualRect(UIElement element, FrameworkElement forWho)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Rect val = default;
		try
		{
			return GetVisualRectUnsafe(element, forWho);
		}
		catch (ArgumentException)
		{
			val = default;
		}
		catch (InvalidOperationException)
		{
			val = default;
		}
		return val;
	}

	public static Rect GetVisualRectUnsafe(UIElement element, FrameworkElement forWho)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (element is Path)
		{
			Rect val = GetPathBounds((Path)element);
			DependencyObject parent = VisualTreeWalker.GetParent((DependencyObject)(object)element);
			Canvas val2 = (Canvas)(object)((parent is Canvas) ? parent : null);
			if (val2 != null)
			{
				val = val.Offseted(0.0 - val.Left, 0.0 - val.Top);
				val = val.Offseted(Canvas.GetLeft(element), Canvas.GetTop(element));
				GeneralTransform val3 = ((UIElement)val2).TransformToVisual((UIElement)(object)forWho);
				return val3.TransformBounds(val);
			}
			GeneralTransform val4 = element.TransformToVisual((UIElement)(object)forWho);
			return val4.TransformBounds(val);
		}
		if (element != null)
		{
			GeneralTransform val5 = element.TransformToVisual((UIElement)(object)forWho);
			Point val6 = new Point(0.0, 0.0);
			Point val7 = new Point(((FrameworkElement)element).ActualWidth, ((FrameworkElement)element).ActualHeight);
			val6 = val5.Transform(val6);
			val7 = val5.Transform(val7);
			return new Rect(val6, val7);
		}
		return new Rect(new Point(0.0, 0.0), new Point(0.0, 0.0));
	}

	public static Rect GetVisualBoundingRect(FrameworkElement element, FrameworkElement forWho)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Rect val = default;
		try
		{
			return GetVisualBoundingRectUnsafe(element, forWho);
		}
		catch (ArgumentException)
		{
			val = default;
		}
		catch (InvalidOperationException)
		{
			val = default;
		}
		return val;
	}

	public static Rect GetVisualBoundingRectUnsafe(FrameworkElement element, FrameworkElement forWho)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		Rect val = default;
		Rect val2;
		if (element is Path)
		{
			val2 = GetPathBounds((Path)element);
			val2.Width = Math.Max(element.ActualWidth, val2.Width);
			val2.Height = Math.Max(element.ActualHeight, val2.Height);
		}
		else
		{
			val2 = element.GetDescendantBounds();
		}
		if (forWho != null)
		{
			GeneralTransform val3 = ((UIElement)element).TransformToVisual((UIElement)(object)forWho);
			val = val3.TransformBounds(val2);
		}
		else
		{
			val = val2;
		}
		if (val.IsEmpty || val == _invalidRect)
		{
			val = default;
		}
		return val;
	}

	public static bool TryGetPosition(this MouseEventArgs e, UIElement relativeTo, out Point pos)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		pos = default;
		try
		{
			pos = e.GetPosition(relativeTo);
		}
		catch (ArgumentException)
		{
			return false;
		}
		return true;
	}

	public static Rect GetUIElementBounds(UIElement element)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Path val = (Path)(object)((element is Path) ? element : null);
		if (val != null)
		{
			return GetPathBounds(val);
		}
		return new Rect(0.0, 0.0, (double)((DependencyObject)element).GetValue(FrameworkElement.ActualWidthProperty), (double)((DependencyObject)element).GetValue(FrameworkElement.ActualHeightProperty));
	}

	public static Point GetPreferredRelativePosition(FrameworkElement element, FrameworkElement forWho, FrameworkElement relativeTo, Placement placement)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		return GetPreferredRelativePosition(element, forWho, relativeTo, placement, new Point(0.0, 0.0), forceOffset: false);
	}

	public static Point GetPreferredRelativePosition(FrameworkElement element, FrameworkElement forWho, FrameworkElement relativeTo, Placement placement, Point offsetXY, bool forceOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		Rect relativeToRect = default;
		if (relativeTo != null)
		{
			relativeToRect = GetVisualBoundingRect(relativeTo, forWho);
		}
		if (placement == Placement.NearMouse)
		{
			return Mouse.GetPosition((UIElement)(object)forWho).Offseted(2.0, 2.0);
		}
		return GetPreferredRelativePosition(relativeToRect, ((UIElement)element).DesiredSize, placement, offsetXY, forceOffset);
	}

	public static Point GetPreferredRelativePosition(Rect relativeToRect, Size desiredSize, Placement placement, Point offsetXY, bool forceOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		Point result = default;
		switch (placement)
		{
		case Placement.RightOfTopRight:
		case Placement.RightOfCenterRight:
		case Placement.RightOfBottomRight:
			result.X = relativeToRect.Right + offsetXY.X;
			break;
		case Placement.LeftOfTopLeft:
		case Placement.LeftOfCenterLeft:
		case Placement.LeftOfBottomLeft:
			result.X = relativeToRect.Left - desiredSize.Width - offsetXY.X;
			break;
		case Placement.AboveTopLeft:
		case Placement.BelowBottomLeft:
			result.X = relativeToRect.Left;
			break;
		case Placement.AboveCenter:
		case Placement.BelowCenter:
			result.X = relativeToRect.Left + (relativeToRect.Width - desiredSize.Width) / 2.0;
			break;
		case Placement.AboveTopRight:
		case Placement.BelowBottomRight:
			result.X = relativeToRect.Right - desiredSize.Width;
			break;
		case Placement.AboveBottomLeft:
		case Placement.RightOfTopLeft:
		case Placement.RightOfCenterLeft:
			result.X = relativeToRect.Left + offsetXY.X;
			break;
		case Placement.LeftOfTopRight:
		case Placement.LeftOfCenterRight:
			result.X = relativeToRect.Right - desiredSize.Width - offsetXY.X;
			break;
		}
		switch (placement)
		{
		case Placement.RightOfTopRight:
		case Placement.RightOfTopLeft:
		case Placement.LeftOfTopLeft:
		case Placement.LeftOfTopRight:
			result.Y = relativeToRect.Top;
			break;
		case Placement.RightOfCenterRight:
		case Placement.LeftOfCenterLeft:
		case Placement.RightOfCenterLeft:
		case Placement.LeftOfCenterRight:
			result.Y = relativeToRect.Top + (relativeToRect.Height - desiredSize.Height) / 2.0;
			break;
		case Placement.RightOfBottomRight:
		case Placement.LeftOfBottomLeft:
			result.Y = relativeToRect.Bottom - desiredSize.Height;
			break;
		case Placement.AboveTopLeft:
		case Placement.AboveCenter:
		case Placement.AboveTopRight:
			result.Y = relativeToRect.Top - desiredSize.Height - offsetXY.Y;
			break;
		case Placement.AboveBottomLeft:
			result.Y = relativeToRect.Bottom - offsetXY.Y - desiredSize.Height;
			break;
		case Placement.BelowCenter:
		case Placement.BelowBottomLeft:
		case Placement.BelowBottomRight:
			result.Y = relativeToRect.Bottom + offsetXY.Y;
			break;
		}
		if (forceOffset)
		{
			switch (placement)
			{
			case Placement.RightOfTopRight:
			case Placement.RightOfTopLeft:
			case Placement.LeftOfTopLeft:
			case Placement.LeftOfTopRight:
				result.Y -= offsetXY.Y;
				break;
			case Placement.RightOfCenterRight:
			case Placement.RightOfBottomRight:
			case Placement.LeftOfCenterLeft:
			case Placement.LeftOfBottomLeft:
			case Placement.RightOfCenterLeft:
			case Placement.LeftOfCenterRight:
				result.Y += offsetXY.Y;
				break;
			case Placement.AboveTopLeft:
			case Placement.AboveTopRight:
			case Placement.BelowBottomLeft:
				result.X -= offsetXY.X;
				break;
			case Placement.AboveCenter:
			case Placement.BelowCenter:
			case Placement.BelowBottomRight:
				result.X += offsetXY.X;
				break;
			}
		}
		return result;
	}

	static UIHelpers()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected Obj, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected Obj, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected Obj, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected Obj, but got Unknown
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected Obj, but got Unknown
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected Obj, but got Unknown
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
	}
}
