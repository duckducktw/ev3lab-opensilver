using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Shapes;

namespace NationalInstruments.Controls;

public class LVArc : ContentControl
{
	public static readonly DependencyProperty StrokeThicknessProperty = DependencyProperty.Register("StrokeThickness", typeof(double), typeof(LVArc), new PropertyMetadata((object)1.0, (PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (sender is LVArc lVArc)
		{
			lVArc.OnStrokeThicknessChanged(e);
		}
	})));

	public static readonly DependencyProperty StartPointProperty = DependencyProperty.Register("StartPoint", typeof(Point), typeof(LVArc), new PropertyMetadata((PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is LVArc lVArc)
		{
			lVArc.OnStartPointChanged();
		}
	})));

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "EndPoint", Justification = "EndPoint is correct naming for intention")]
	public static readonly DependencyProperty EndPointProperty = DependencyProperty.Register("EndPoint", typeof(Point), typeof(LVArc), new PropertyMetadata((PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is LVArc lVArc)
		{
			lVArc.OnEndPointChanged();
		}
	})));

	public static readonly DependencyProperty DataProperty = DependencyProperty.Register("Data", typeof(Geometry), typeof(LVArc), new PropertyMetadata((PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is LVArc lVArc)
		{
			lVArc.OnDataChanged();
		}
	})));

	public static readonly DependencyProperty StrokeProperty = DependencyProperty.Register("Stroke", typeof(Brush), typeof(LVArc), new PropertyMetadata((PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is LVArc lVArc)
		{
			lVArc.OnStrokeChanged();
		}
	})));

	public static readonly DependencyProperty FillProperty = DependencyProperty.Register("Fill", typeof(Brush), typeof(LVArc), new PropertyMetadata((PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is LVArc lVArc)
		{
			lVArc.OnFillChanged();
		}
	})));

	public static readonly DependencyProperty CompletePieProperty = DependencyProperty.Register("CompletePie", typeof(bool), typeof(LVArc), new PropertyMetadata((object)false, (PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is LVArc lVArc)
		{
			lVArc.OnCompletePieChanged();
		}
	})));

	public static readonly DependencyProperty StrokeDashArrayProperty = DependencyProperty.Register("StrokeDashArray", typeof(DoubleCollection), typeof(LVArc), (PropertyMetadata)null);

	public static readonly DependencyProperty StrokeEndLineCapProperty = DependencyProperty.Register("StrokeEndLineCap", typeof(PenLineCap), typeof(LVArc), (PropertyMetadata)null);

	public static readonly DependencyProperty StrokeDashCapProperty = DependencyProperty.Register("StrokeDashCap", typeof(PenLineCap), typeof(LVArc), (PropertyMetadata)null);

	public static readonly DependencyProperty StrokeStartLineCapProperty = DependencyProperty.Register("StrokeStartLineCap", typeof(PenLineCap), typeof(LVArc), (PropertyMetadata)null);

	public static readonly DependencyProperty StrokeDashOffsetProperty = DependencyProperty.Register("StrokeDashOffset", typeof(double), typeof(LVArc), (PropertyMetadata)null);

	public static readonly DependencyProperty StrokeLineJoinProperty = DependencyProperty.Register("StrokeLineJoin", typeof(PenLineJoin), typeof(LVArc), (PropertyMetadata)null);

	public static readonly DependencyProperty StrokeMiterLimitProperty = DependencyProperty.Register("StrokeMiterLimit", typeof(double), typeof(LVArc), (PropertyMetadata)null);

	[Category("Appearance")]
	public double StrokeThickness
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(StrokeThicknessProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(StrokeThicknessProperty, (object)value);
		}
	}

	[Category("Layout")]
	public Point StartPoint
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Point)((DependencyObject)this).GetValue(StartPointProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(StartPointProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "EndPoint", Justification = "EndPoint is correct naming for intention")]
	[Category("Layout")]
	public Point EndPoint
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Point)((DependencyObject)this).GetValue(EndPointProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(EndPointProperty, (object)value);
		}
	}

	[Category("Layout")]
	public Geometry Data
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Geometry)((DependencyObject)this).GetValue(DataProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DataProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public Brush Stroke
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(StrokeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(StrokeProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public Brush Fill
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(FillProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FillProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public bool CompletePie
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(CompletePieProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CompletePieProperty, (object)value);
		}
	}

	[Category("Appearance")]
	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "Wraps property built in to Path")]
	public DoubleCollection StrokeDashArray
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (DoubleCollection)((DependencyObject)this).GetValue(StrokeDashArrayProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(StrokeDashArrayProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public PenLineCap StrokeEndLineCap
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (PenLineCap)((DependencyObject)this).GetValue(StrokeEndLineCapProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(StrokeEndLineCapProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public PenLineCap StrokeDashCap
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (PenLineCap)((DependencyObject)this).GetValue(StrokeDashCapProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(StrokeDashCapProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public PenLineCap StrokeStartLineCap
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (PenLineCap)((DependencyObject)this).GetValue(StrokeStartLineCapProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(StrokeStartLineCapProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public double StrokeDashOffset
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(StrokeDashOffsetProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(StrokeDashOffsetProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public PenLineJoin StrokeLineJoin
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (PenLineJoin)((DependencyObject)this).GetValue(StrokeLineJoinProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(StrokeLineJoinProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public double StrokeMiterLimit
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(StrokeMiterLimitProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(StrokeMiterLimitProperty, (object)value);
		}
	}

	private void ArcSizeChanged(object sender, SizeChangedEventArgs e)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		if (Data == null)
		{
			return;
		}
		PathGeometry val = (PathGeometry)Data;
		PathFigure val2 = ((PresentationFrameworkCollection<PathFigure>)(object)val.Figures)[0];
		if (((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Count <= 0)
		{
			return;
		}
		PathSegment val3 = ((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments)[0];
		ArcSegment val4 = (ArcSegment)(object)((val3 is ArcSegment) ? val3 : null);
		Size size = val4.Size;
		double width = size.Width;
		Size newSize = e.NewSize;
		if (width == (newSize.Width - StrokeThickness) / 2.0)
		{
			Size size2 = val4.Size;
			double height = size2.Height;
			Size newSize2 = e.NewSize;
			if (height == (newSize2.Height - StrokeThickness) / 2.0)
			{
				return;
			}
		}
		Size newSize3 = e.NewSize;
		double num = newSize3.Width;
		Size newSize4 = e.NewSize;
		double num2 = newSize4.Height;
		if (num < StrokeThickness + 1.0)
		{
			num = StrokeThickness + 1.0;
		}
		if (num2 < StrokeThickness + 1.0)
		{
			num2 = StrokeThickness + 1.0;
		}
		Point startPoint = StartPoint;
		double y = startPoint.Y;
		Size size3 = val4.Size;
		double num3 = y - size3.Height - StrokeThickness / 2.0;
		Size size4 = val4.Size;
		double y2 = num3 / size4.Height;
		Point startPoint2 = StartPoint;
		double x = startPoint2.X;
		Size size5 = val4.Size;
		double num4 = x - size5.Width - StrokeThickness / 2.0;
		Size size6 = val4.Size;
		double num5 = Math.Atan2(y2, num4 / size6.Width);
		Point endPoint = EndPoint;
		double y3 = endPoint.Y;
		Size size7 = val4.Size;
		double num6 = y3 - size7.Height - StrokeThickness / 2.0;
		Size size8 = val4.Size;
		double y4 = num6 / size8.Height;
		Point endPoint2 = EndPoint;
		double x2 = endPoint2.X;
		Size size9 = val4.Size;
		double num7 = x2 - size9.Width - StrokeThickness / 2.0;
		Size size10 = val4.Size;
		double num8 = Math.Atan2(y4, num7 / size10.Width);
		val4.Size = new Size((num - StrokeThickness) / 2.0, (num2 - StrokeThickness) / 2.0);
		Size size11 = val4.Size;
		double num9 = size11.Width + StrokeThickness / 2.0;
		Size size12 = val4.Size;
		double num10 = num9 + size12.Width * Math.Cos(num5);
		Size size13 = val4.Size;
		double num11 = size13.Height + StrokeThickness / 2.0;
		Size size14 = val4.Size;
		StartPoint = new Point(num10, num11 + size14.Height * Math.Sin(num5));
		Size size15 = val4.Size;
		double num12 = size15.Width + StrokeThickness / 2.0;
		Size size16 = val4.Size;
		double num13 = num12 + size16.Width * Math.Cos(num8);
		Size size17 = val4.Size;
		double num14 = size17.Height + StrokeThickness / 2.0;
		Size size18 = val4.Size;
		EndPoint = new Point(num13, num14 + size18.Height * Math.Sin(num8));
		if (((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Count > 1)
		{
			((LineSegment)((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments)[1]).Point = new Point(num / 2.0, num2 / 2.0);
			((LineSegment)((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments)[2]).Point = StartPoint;
		}
	}

	private void SetArcPoint()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (Data != null)
		{
			PathGeometry val = (PathGeometry)Data;
			PathFigure val2 = ((PresentationFrameworkCollection<PathFigure>)(object)val.Figures)[0];
			StartPoint = val2.StartPoint;
			if (((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Count > 0)
			{
				PathSegment val3 = ((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments)[0];
				ArcSegment val4 = (ArcSegment)(object)((val3 is ArcSegment) ? val3 : null);
				EndPoint = val4.Point;
			}
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "e", Justification = "Will be used later")]
	private void OnStrokeThicknessChanged(DependencyPropertyChangedEventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		((Shape)(Path)((ContentControl)this).Content).StrokeThickness = StrokeThickness;
	}

	private void OnStartPointChanged()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (Data != null)
		{
			PathGeometry val = (PathGeometry)Data;
			PathFigure val2 = ((PresentationFrameworkCollection<PathFigure>)(object)val.Figures)[0];
			val2.StartPoint = StartPoint;
		}
	}

	private void OnEndPointChanged()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (Data == null)
		{
			return;
		}
		PathGeometry val = (PathGeometry)Data;
		if (((PresentationFrameworkCollection<PathFigure>)(object)val.Figures).Count > 0)
		{
			PathFigure val2 = ((PresentationFrameworkCollection<PathFigure>)(object)val.Figures)[0];
			if (((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Count > 0)
			{
				PathSegment val3 = ((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments)[0];
				ArcSegment val4 = (ArcSegment)(object)((val3 is ArcSegment) ? val3 : null);
				val4.Point = EndPoint;
			}
		}
	}

	public LVArc()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected Obj, but got Unknown
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected Obj, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected Obj, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Expected Obj, but got Unknown
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Expected Obj, but got Unknown
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Expected Obj, but got Unknown
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		Path content = new Path();
		((ContentControl)this).Content = content;
		((FrameworkElement)this).SizeChanged += ArcSizeChanged;
		((FrameworkElement)this).Loaded += Arc_Loaded;
		Binding val = new Binding("StrokeDashArray");
		val.Mode = (BindingMode)1;
		val.Source = this;
		((FrameworkElement)(Path)((ContentControl)this).Content).SetBinding(Shape.StrokeDashArrayProperty, val);
		Binding val2 = new Binding("StrokeDashCap");
		val2.Mode = (BindingMode)1;
		val2.Source = this;
		((FrameworkElement)(Path)((ContentControl)this).Content).SetBinding(Shape.StrokeDashCapProperty, val2);
		Binding val3 = new Binding("StrokeDashOffset");
		val3.Mode = (BindingMode)1;
		val3.Source = this;
		((FrameworkElement)(Path)((ContentControl)this).Content).SetBinding(Shape.StrokeDashOffsetProperty, val3);
		Binding val4 = new Binding("StrokeEndLineCap");
		val4.Mode = (BindingMode)1;
		val4.Source = this;
		((FrameworkElement)(Path)((ContentControl)this).Content).SetBinding(Shape.StrokeEndLineCapProperty, val4);
		Binding val5 = new Binding("StrokeMiterLimit");
		val5.Mode = (BindingMode)1;
		val5.Source = this;
		((FrameworkElement)(Path)((ContentControl)this).Content).SetBinding(Shape.StrokeMiterLimitProperty, val5);
		Binding val6 = new Binding("StrokeLineJoin");
		val6.Mode = (BindingMode)1;
		val6.Source = this;
		((FrameworkElement)(Path)((ContentControl)this).Content).SetBinding(Shape.StrokeLineJoinProperty, val6);
		Binding val7 = new Binding("StrokeStartLineCap");
		val7.Mode = (BindingMode)1;
		val7.Source = this;
		((FrameworkElement)(Path)((ContentControl)this).Content).SetBinding(Shape.StrokeStartLineCapProperty, val7);
	}

	private void Arc_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		((Path)((ContentControl)this).Content).Data = Data;
		((Shape)(Path)((ContentControl)this).Content).Stroke = Stroke;
		((Shape)(Path)((ContentControl)this).Content).Fill = Fill;
		SetArcPoint();
	}

	private void OnDataChanged()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		((Path)((ContentControl)this).Content).Data = Data;
		SetArcPoint();
		OnCompletePieChanged();
	}

	private void OnStrokeChanged()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		((Shape)(Path)((ContentControl)this).Content).Stroke = Stroke;
	}

	private void OnFillChanged()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		((Shape)(Path)((ContentControl)this).Content).Fill = Fill;
	}

	private void OnCompletePieChanged()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected Obj, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		PathGeometry val = (PathGeometry)Data;
		if (val == null)
		{
			return;
		}
		PathFigureCollection figures = val.Figures;
		PathFigure val2 = ((IEnumerable<PathFigure>)figures).FirstOrDefault();
		if (val2 == null)
		{
			return;
		}
		if (CompletePie)
		{
			if (((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Count > 2)
			{
				((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).RemoveAt(2);
			}
			if (((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Count > 1)
			{
				((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).RemoveAt(1);
			}
			LineSegment val3 = new LineSegment();
			val3.Point = new Point(((FrameworkElement)this).Width / 2.0, ((FrameworkElement)this).Height / 2.0);
			LineSegment val4 = new LineSegment();
			val4.Point = val2.StartPoint;
			((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Add((PathSegment)(object)val3);
			((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Add((PathSegment)(object)val4);
		}
		else if (((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Count > 2)
		{
			((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).RemoveAt(2);
			((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).RemoveAt(1);
			((Path)((ContentControl)this).Content).Data = Data;
		}
	}

	static LVArc()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected Obj, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected Obj, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Expected Obj, but got Unknown
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected Obj, but got Unknown
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Expected Obj, but got Unknown
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected Obj, but got Unknown
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Expected Obj, but got Unknown
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Expected Obj, but got Unknown
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Expected Obj, but got Unknown
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Expected Obj, but got Unknown
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Expected Obj, but got Unknown
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Expected Obj, but got Unknown
	}
}
