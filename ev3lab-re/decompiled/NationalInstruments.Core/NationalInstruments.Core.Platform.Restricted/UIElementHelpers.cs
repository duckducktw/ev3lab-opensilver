using System.Windows;
using NationalInstruments.Core.Restricted;

namespace NationalInstruments.Core.Platform.Restricted;

public static class UIElementHelpers
{
	public static Point Offseted(this Point point, double deltaX, double deltaY)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		point.X += deltaX;
		point.Y += deltaY;
		return point;
	}

	public static Rect Offseted(this Rect rect, Point delta)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		rect.X += delta.X;
		rect.Y += delta.Y;
		return rect;
	}

	public static Rect Offseted(this Rect rect, double deltaX, double deltaY)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		rect.X += deltaX;
		rect.Y += deltaY;
		return rect;
	}

	public static Rect Inflated(this Rect rect, double x, double y)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		rect.X -= x;
		double num = rect.Width + x * 2.0;
		rect.Width = ((num > 0.0) ? num : 0.0);
		rect.Y -= y;
		double num2 = rect.Height + y * 2.0;
		rect.Height = ((num2 > 0.0) ? num2 : 0.0);
		return rect;
	}

	public static Point TopLeft(this Rect rect)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		return new Point(rect.X, rect.Y);
	}

	public static Point BottomLeft(this Rect rect)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		return new Point(rect.X, rect.Y + rect.Height);
	}

	public static Point TopRight(this Rect rect)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		return new Point(rect.X + rect.Width, rect.Y);
	}

	public static Point BottomRight(this Rect rect)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		return new Point(rect.X + rect.Width, rect.Y + rect.Height);
	}

	public static Point Negated(this Point point)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		return new Point(0.0 - point.X, 0.0 - point.Y);
	}

	public static Size Size(this Rect rect)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		return new Size(rect.Width, rect.Height);
	}

	public static object GetPseudoInheritedValue(this DependencyObject element, DependencyProperty property)
	{
		DependencyObject val = element;
		bool flag = false;
		UIElement rootVisual = UIHelpers.RootVisual;
		while (element != null)
		{
			object obj = element.ReadLocalValue(property);
			if (obj != DependencyProperty.UnsetValue)
			{
				return obj;
			}
			element = VisualTreeWalker.GetParent(element);
			if ((object)element == rootVisual)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			object obj2 = ((DependencyObject)rootVisual).ReadLocalValue(property);
			if (obj2 != DependencyProperty.UnsetValue)
			{
				return obj2;
			}
		}
		return val.GetValue(property);
	}

	public static object GetInheritedValue(this DependencyObject element, DependencyProperty property)
	{
		return element.GetPseudoInheritedValue(property);
	}
}
