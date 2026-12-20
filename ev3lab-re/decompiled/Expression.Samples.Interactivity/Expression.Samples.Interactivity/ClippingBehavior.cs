using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interactivity;
using System.Windows.Media;

namespace Expression.Samples.Interactivity;

public class ClippingBehavior : Behavior<FrameworkElement>
{
	public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.Register("CornerRadius", typeof(CornerRadius), typeof(ClippingBehavior), new PropertyMetadata((object)default(CornerRadius)));

	public static readonly DependencyProperty MarginProperty = DependencyProperty.Register("Margin", typeof(Thickness), typeof(ClippingBehavior), new PropertyMetadata((object)default(Thickness)));

	public CornerRadius CornerRadius
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (CornerRadius)((DependencyObject)this).GetValue(CornerRadiusProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(CornerRadiusProperty, (object)value);
		}
	}

	public Thickness Margin
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Thickness)((DependencyObject)this).GetValue(MarginProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(MarginProperty, (object)value);
		}
	}

	protected virtual CornerRadius CalculatedCornerRadius
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			if (((DependencyObject)this).ReadLocalValue(CornerRadiusProperty) == DependencyProperty.UnsetValue)
			{
				FrameworkElement val = AssociatedObject;
				Border val2 = (Border)(object)((val is Border) ? val : null);
				if (val2 != null)
				{
					return val2.CornerRadius;
				}
			}
			return CornerRadius;
		}
	}

	protected override void OnAttached()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		base.OnAttached();
		AssociatedObject.SizeChanged += HandleSizeChanged;
	}

	protected override void OnDetaching()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		base.OnDetaching();
		AssociatedObject.SizeChanged -= HandleSizeChanged;
	}

	private void HandleSizeChanged(object sender, EventArgs e)
	{
		UpdateClipping();
	}

	protected virtual void UpdateClipping()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected Obj, but got Unknown
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected Obj, but got Unknown
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Expected Obj, but got Unknown
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Expected Obj, but got Unknown
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Expected Obj, but got Unknown
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Expected Obj, but got Unknown
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Expected Obj, but got Unknown
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Expected Obj, but got Unknown
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Expected Obj, but got Unknown
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected Obj, but got Unknown
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		CornerRadius calculatedCornerRadius = CalculatedCornerRadius;
		double actualWidth = AssociatedObject.ActualWidth;
		Thickness margin = Margin;
		double left = margin.Left;
		Thickness margin2 = Margin;
		double num = Math.Max(0.0, actualWidth - (left + margin2.Right));
		double actualHeight = AssociatedObject.ActualHeight;
		Thickness margin3 = Margin;
		double left2 = margin3.Left;
		Thickness margin4 = Margin;
		double num2 = Math.Max(0.0, actualHeight - (left2 + margin4.Right));
		Thickness margin5 = Margin;
		double left3 = margin5.Left;
		Thickness margin6 = Margin;
		Rect rect = new Rect(left3, margin6.Top, num, num2);
		if (calculatedCornerRadius.BottomLeft == calculatedCornerRadius.BottomRight && calculatedCornerRadius.BottomLeft == calculatedCornerRadius.TopLeft && calculatedCornerRadius.BottomLeft == calculatedCornerRadius.TopRight)
		{
			FrameworkElement val = AssociatedObject;
			RectangleGeometry val2 = new RectangleGeometry();
			val2.Rect = rect;
			val2.RadiusX = calculatedCornerRadius.BottomLeft;
			val2.RadiusY = calculatedCornerRadius.BottomRight;
			((UIElement)val).Clip = (Geometry)(object)val2;
			return;
		}
		PathGeometry val3 = new PathGeometry();
		PathFigure val4 = new PathFigure();
		((PresentationFrameworkCollection<PathFigure>)(object)val3.Figures).Add(val4);
		val4.StartPoint = new Point(rect.Left + calculatedCornerRadius.TopLeft, rect.Top);
		PathSegmentCollection segments = val4.Segments;
		LineSegment val5 = new LineSegment();
		val5.Point = new Point(rect.Right - calculatedCornerRadius.TopRight, rect.Top);
		((PresentationFrameworkCollection<PathSegment>)(object)segments).Add((PathSegment)(object)val5);
		PathSegmentCollection segments2 = val4.Segments;
		ArcSegment val6 = new ArcSegment();
		val6.Point = new Point(rect.Right, rect.Top + calculatedCornerRadius.TopRight);
		val6.RotationAngle = 90.0;
		val6.IsLargeArc = false;
		val6.Size = new Size(calculatedCornerRadius.TopRight, calculatedCornerRadius.TopRight);
		val6.SweepDirection = (SweepDirection)1;
		((PresentationFrameworkCollection<PathSegment>)(object)segments2).Add((PathSegment)(object)val6);
		PathSegmentCollection segments3 = val4.Segments;
		LineSegment val7 = new LineSegment();
		val7.Point = new Point(rect.Right, rect.Bottom - calculatedCornerRadius.BottomRight);
		((PresentationFrameworkCollection<PathSegment>)(object)segments3).Add((PathSegment)(object)val7);
		PathSegmentCollection segments4 = val4.Segments;
		ArcSegment val8 = new ArcSegment();
		val8.Point = new Point(rect.Right - calculatedCornerRadius.BottomRight, rect.Bottom);
		val8.RotationAngle = 90.0;
		val8.IsLargeArc = false;
		val8.Size = new Size(calculatedCornerRadius.BottomRight, calculatedCornerRadius.BottomRight);
		val8.SweepDirection = (SweepDirection)1;
		((PresentationFrameworkCollection<PathSegment>)(object)segments4).Add((PathSegment)(object)val8);
		PathSegmentCollection segments5 = val4.Segments;
		LineSegment val9 = new LineSegment();
		val9.Point = new Point(rect.Left + calculatedCornerRadius.BottomLeft, rect.Bottom);
		((PresentationFrameworkCollection<PathSegment>)(object)segments5).Add((PathSegment)(object)val9);
		PathSegmentCollection segments6 = val4.Segments;
		ArcSegment val10 = new ArcSegment();
		val10.Point = new Point(rect.Left, rect.Bottom - calculatedCornerRadius.BottomLeft);
		val10.RotationAngle = 90.0;
		val10.IsLargeArc = false;
		val10.Size = new Size(calculatedCornerRadius.BottomLeft, calculatedCornerRadius.BottomLeft);
		val10.SweepDirection = (SweepDirection)1;
		((PresentationFrameworkCollection<PathSegment>)(object)segments6).Add((PathSegment)(object)val10);
		PathSegmentCollection segments7 = val4.Segments;
		LineSegment val11 = new LineSegment();
		val11.Point = new Point(rect.Left, rect.Top + calculatedCornerRadius.TopLeft);
		((PresentationFrameworkCollection<PathSegment>)(object)segments7).Add((PathSegment)(object)val11);
		PathSegmentCollection segments8 = val4.Segments;
		ArcSegment val12 = new ArcSegment();
		val12.Point = new Point(rect.Left + calculatedCornerRadius.TopLeft, rect.Top);
		val12.RotationAngle = 90.0;
		val12.IsLargeArc = false;
		val12.Size = new Size(calculatedCornerRadius.TopLeft, calculatedCornerRadius.TopLeft);
		val12.SweepDirection = (SweepDirection)1;
		((PresentationFrameworkCollection<PathSegment>)(object)segments8).Add((PathSegment)(object)val12);
		val4.IsClosed = true;
		((UIElement)AssociatedObject).Clip = (Geometry)(object)val3;
	}

	static ClippingBehavior()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
	}
}
