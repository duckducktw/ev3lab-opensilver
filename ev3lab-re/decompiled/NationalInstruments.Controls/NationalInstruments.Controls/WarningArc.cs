using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace NationalInstruments.Controls;

public class WarningArc : Control
{
	private const double ArcWidth = 20.0;

	private double _radius;

	private Point _center = default;

	public static readonly DependencyProperty MinimumAngleProperty = DependencyProperty.Register("MinimumAngle", typeof(double), typeof(WarningArc), new PropertyMetadata((object)80.0, (PropertyChangedCallback)OnMinimumAngleChanged));

	public static readonly DependencyProperty MaximumAngleProperty = DependencyProperty.Register("MaximumAngle", typeof(double), typeof(WarningArc), new PropertyMetadata((object)120.0, (PropertyChangedCallback)OnMaximumAngleChanged));

	public static readonly DependencyProperty ArcBrushProperty = DependencyProperty.Register("ArcBrush", typeof(Brush), typeof(WarningArc), new PropertyMetadata((PropertyChangedCallback)OnArcBrushChanged));

	protected Path WarningArcPath { get; set; }

	public double MinimumAngle
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(MinimumAngleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MinimumAngleProperty, (object)value);
		}
	}

	public double MaximumAngle
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(MaximumAngleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MaximumAngleProperty, (object)value);
		}
	}

	public Brush ArcBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(ArcBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ArcBrushProperty, (object)value);
		}
	}

	public WarningArc()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		base.DefaultStyleKey = typeof(WarningArc);
	}

	public override void OnApplyTemplate()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		base.OnApplyTemplate();
		DependencyObject templateChild = base.GetTemplateChild("WarningArcPath");
		WarningArcPath = (Path)(object)((templateChild is Path) ? templateChild : null);
		if (WarningArcPath != null)
		{
			((Shape)WarningArcPath).Stroke = ArcBrush;
			UpdateWarningArc();
		}
		((FrameworkElement)this).SizeChanged += WarningArcSizeChanged;
	}

	private static void OnMinimumAngleChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		WarningArc warningArc = (WarningArc)sender;
		warningArc.MinimumAngleChanged();
	}

	internal void MinimumAngleChanged()
	{
		UpdateWarningArc();
	}

	private static void OnMaximumAngleChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		WarningArc warningArc = (WarningArc)sender;
		warningArc.MaximumAngleChanged();
	}

	internal void MaximumAngleChanged()
	{
		UpdateWarningArc();
	}

	private static void OnArcBrushChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		WarningArc warningArc = (WarningArc)sender;
		warningArc.ArcBrushChanged();
	}

	internal void ArcBrushChanged()
	{
		if (WarningArcPath != null)
		{
			((Shape)WarningArcPath).Stroke = ArcBrush;
		}
	}

	private void WarningArcSizeChanged(object sender, SizeChangedEventArgs args)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		Size newSize = args.NewSize;
		if (newSize.Width != 0.0)
		{
			Size newSize2 = args.NewSize;
			if (newSize2.Height != 0.0)
			{
				Size newSize3 = args.NewSize;
				_radius = newSize3.Width / 2.0;
				_radius -= 10.0;
				ref Point center = ref _center;
				Size newSize4 = args.NewSize;
				center.X = newSize4.Width / 2.0;
				ref Point center2 = ref _center;
				Size newSize5 = args.NewSize;
				center2.Y = newSize5.Height / 2.0;
				UpdateWarningArc();
			}
		}
	}

	private void UpdateWarningArc()
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Expected Obj, but got Unknown
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Expected Obj, but got Unknown
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Expected Obj, but got Unknown
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Expected Obj, but got Unknown
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Expected Obj, but got Unknown
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Expected Obj, but got Unknown
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		if (WarningArcPath == null || !(_center.X > 20.0) || !(_center.Y > 20.0))
		{
			return;
		}
		MinimumAngle %= 360.0;
		if (MinimumAngle < 0.0)
		{
			MinimumAngle += 360.0;
		}
		MaximumAngle %= 360.0;
		if (MaximumAngle < 0.0)
		{
			MaximumAngle += 360.0;
		}
		Point startPoint = default;
		double num = MinimumAngle / 180.0;
		startPoint.X = _radius * Math.Cos(Math.PI * num) + _center.X;
		startPoint.Y = _radius * Math.Sin(Math.PI * num) + _center.Y;
		Point point = default;
		double num2 = MaximumAngle / 180.0;
		point.X = _radius * Math.Cos(Math.PI * num2) + _center.X;
		point.Y = _radius * Math.Sin(Math.PI * num2) + _center.Y;
		if (WarningArcPath.Data == null)
		{
			return;
		}
		PathGeometry val = (PathGeometry)WarningArcPath.Data;
		if (val.Figures == null || ((PresentationFrameworkCollection<PathFigure>)(object)val.Figures).Count <= 0)
		{
			return;
		}
		PathFigure val2 = ((PresentationFrameworkCollection<PathFigure>)(object)val.Figures)[0];
		PathFigure val3 = new PathFigure();
		val3.StartPoint = startPoint;
		val3.IsClosed = val2.IsClosed;
		val3.IsFilled = val2.IsFilled;
		if (val2.Segments != null && ((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Count > 0 && ((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments)[0] is ArcSegment)
		{
			ArcSegment val4 = (ArcSegment)((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments)[0];
			ArcSegment val5 = new ArcSegment();
			val5.Point = point;
			double num3 = MaximumAngle - MinimumAngle;
			if (num3 < 0.0)
			{
				num3 += 360.0;
			}
			val5.IsLargeArc = num3 > 180.0;
			val5.RotationAngle = val4.RotationAngle;
			double num4 = 10.0;
			val5.Size = new Size(_center.X - num4, _center.Y - num4);
			val5.SweepDirection = val4.SweepDirection;
			((PresentationFrameworkCollection<PathSegment>)(object)val3.Segments).Add((PathSegment)(object)val5);
		}
		PathGeometry val6 = new PathGeometry();
		val6.Figures = new PathFigureCollection();
		((PresentationFrameworkCollection<PathFigure>)(object)val6.Figures).Add(val3);
		WarningArcPath.Data = (Geometry)(object)val6;
	}

	static WarningArc()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected Obj, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected Obj, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected Obj, but got Unknown
	}
}
