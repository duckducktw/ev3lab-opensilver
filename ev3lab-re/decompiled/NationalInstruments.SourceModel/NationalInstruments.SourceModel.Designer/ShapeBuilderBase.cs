using System;
using System.Diagnostics.CodeAnalysis;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.SourceModel.Designer;

public class ShapeBuilderBase
{
	public static readonly DependencyProperty ShapeTypeProperty = DependencyProperty.RegisterAttached("ShapeType", typeof(string), typeof(ShapeBuilderBase), (PropertyMetadata)null);

	protected static readonly PropertyIdentifier DataIdentifier = new PropertyIdentifier("Data", null);

	public static readonly PropertyIdentifier ShapeTypeIdentifier = new PropertyIdentifier("ShapeType", typeof(ShapeBuilderBase));

	protected static readonly PropertyIdentifier ColorIdentifier = new PropertyIdentifier("Color", null);

	protected static readonly PropertyIdentifier FillIdentifier = new PropertyIdentifier("Fill", null);

	protected XamlElement ShapeColor { get; set; }

	protected XamlElement ShapeFill { get; set; }

	public UIElementModel CurrentShapeElement { get; protected set; }

	public bool Drawing { get; set; }

	public Point InitialPoint
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	protected IActiveTransaction ActiveTransaction { get; set; }

	public string ShapeName { get; set; }

	protected Type ShapeType { get; set; }

	public Panel Panel { get; set; }

	public double DefaultStrokeThickness { get; set; }

	public ICompositionHost Host { get; private set; }

	public static string GetShapeType(DependencyObject obj)
	{
		return (string)obj.GetValue(ShapeTypeProperty);
	}

	public static void SetShapeType(DependencyObject obj, string value)
	{
		obj.SetValue(ShapeTypeProperty, (object)value);
	}

	public ShapeBuilderBase()
	{
	}

	public ShapeBuilderBase(XamlElement el)
	{
		Host = el.Host;
		el.VerifyArgumentIsNotNull("el");
		if (el.IsPureModel)
		{
			el.AddProxiedObject();
		}
		ShapeName = (string)el.GetValueProperty(ShapeTypeIdentifier);
		ShapeColor = el.GetReferenceProperty(ColorIdentifier);
		ShapeFill = el.GetReferenceProperty(FillIdentifier);
		CurrentShapeElement = el as UIElementModel;
		CurrentShapeElement.SetValueProperty(new PropertyIdentifier("UseAdornerThumbs", typeof(DesignerNodeProperties)), true, useTransactions: false);
		CurrentShapeElement.ClearValueProperty(ShapeTypeIdentifier);
	}

	public virtual void BeginShape(Point position)
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public virtual string GetHelperText()
	{
		return string.Empty;
	}

	protected string GetHelperTextFromResource(string resourceName)
	{
		System.Resources.ResourceManager resourceManager = null;
		resourceManager = new System.Resources.ResourceManager("ShapeBuilderText", GetType().Assembly);
		return resourceManager.GetString(resourceName);
	}

	public virtual bool OnMouseUp(Point position)
	{
		Drawing = false;
		if (ActiveTransaction != null)
		{
			ActiveTransaction.Commit();
			ActiveTransaction = null;
		}
		return true;
	}

	public virtual void OnMouseMove(Point position)
	{
	}

	public virtual bool EndShape()
	{
		Drawing = false;
		if (ActiveTransaction != null)
		{
			ActiveTransaction.Commit();
			ActiveTransaction = null;
		}
		return true;
	}

	public virtual void ShapeFinished()
	{
	}

	public virtual void ContinueShape()
	{
	}

	public virtual bool CancelShape()
	{
		Drawing = false;
		if (ActiveTransaction != null)
		{
			ActiveTransaction.Cancel();
			ActiveTransaction = null;
		}
		return true;
	}

	protected void InitializeCommonProperties()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		CurrentShapeElement.SetValueProperty(new PropertyIdentifier("StrokeThickness", null), DefaultStrokeThickness, useTransactions: false);
		UIElementModel currentShapeElement = CurrentShapeElement;
		Point initialPoint = InitialPoint;
		currentShapeElement.Left = initialPoint.X;
		UIElementModel currentShapeElement2 = CurrentShapeElement;
		Point initialPoint2 = InitialPoint;
		currentShapeElement2.Top = initialPoint2.Y;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "shapeType", Justification = "TODO")]
	protected void BeginNewShape(Type shapeType)
	{
		Drawing = true;
		Host.CompositionContainer.GetExportedValue<XamlElementFactory>();
		Element modelForVisual = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)Panel);
		ActiveTransaction = modelForVisual.TransactionManager.BeginTransaction("Add shape", TransactionPurpose.NonUser);
		if (!modelForVisual.Children.Contains(CurrentShapeElement))
		{
			using (IActiveTransaction activeTransaction = modelForVisual.TransactionManager.BeginTransaction("Setup shape", TransactionPurpose.NonUser))
			{
				modelForVisual.Children.Add(CurrentShapeElement);
				activeTransaction.Commit();
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	protected Point GetNextPoint(Point end)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Sqrt(Math.Pow(end.X, 2.0) + Math.Pow(end.Y, 2.0));
		if (end.Y == 0.0 || end.X == 0.0)
		{
			return end;
		}
		double angle = Math.Atan2(end.Y, end.X);
		angle = GetNextAngle(angle);
		return new Point(num * Math.Cos(angle), num * Math.Sin(angle));
	}

	public static double GetNextAngle(double angle)
	{
		angle *= 180.0 / Math.PI;
		double num = angle % 45.0;
		angle = ((num > 22.0) ? (angle - num + 45.0) : ((!(num < -22.0)) ? (angle - num) : (angle - num - 45.0)));
		return angle * (Math.PI / 180.0);
	}

	public static Point TopLeft(PathGeometry pg)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (pg == null)
		{
			return new Point(0.0, 0.0);
		}
		pg = CopyPathGeometry(pg);
		Point result = new Point(double.MaxValue, double.MaxValue);
		double x = result.X;
		Rect bounds = ((Geometry)pg).Bounds;
		result.X = Math.Min(x, bounds.X);
		double y = result.Y;
		Rect bounds2 = ((Geometry)pg).Bounds;
		result.Y = Math.Min(y, bounds2.Y);
		return result;
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public static PathGeometry CopyPathGeometry(PathGeometry pg)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected Obj, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected Obj, but got Unknown
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Expected Obj, but got Unknown
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Expected Obj, but got Unknown
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Expected Obj, but got Unknown
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		if (pg == null)
		{
			return null;
		}
		PathGeometry val = new PathGeometry();
		val.Figures = new PathFigureCollection();
		foreach (PathFigure item in (PresentationFrameworkCollection<PathFigure>)(object)pg.Figures)
		{
			PathFigure val2 = new PathFigure();
			Point startPoint = default;
			Point startPoint2 = item.StartPoint;
			startPoint.X = startPoint2.X;
			Point startPoint3 = item.StartPoint;
			startPoint.Y = startPoint3.Y;
			val2.IsClosed = item.IsClosed;
			val2.StartPoint = startPoint;
			foreach (PathSegment item2 in (PresentationFrameworkCollection<PathSegment>)(object)item.Segments)
			{
				PathSegment val3 = null;
				if (item2 is LineSegment)
				{
					Point point = ((LineSegment)item2).Point;
					LineSegment val4 = new LineSegment();
					val4.Point = point;
					val3 = (PathSegment)(object)val4;
				}
				else if (item2 is BezierSegment)
				{
					Point point2 = ((BezierSegment)item2).Point3;
					BezierSegment val5 = new BezierSegment();
					val5.Point3 = point2;
					point2 = ((BezierSegment)item2).Point2;
					val5.Point2 = point2;
					point2 = ((BezierSegment)item2).Point1;
					val5.Point1 = point2;
					val3 = (PathSegment)(object)val5;
				}
				else if (item2 is QuadraticBezierSegment)
				{
					Point point3 = ((QuadraticBezierSegment)item2).Point2;
					QuadraticBezierSegment val6 = new QuadraticBezierSegment();
					val6.Point2 = point3;
					point3 = ((QuadraticBezierSegment)item2).Point1;
					val6.Point1 = point3;
					val3 = (PathSegment)(object)val6;
				}
				else if (item2 is ArcSegment)
				{
					Point point4 = ((ArcSegment)item2).Point;
					ArcSegment val7 = new ArcSegment();
					val7.Point = point4;
					val7.SweepDirection = ((ArcSegment)item2).SweepDirection;
					val7.Size = ((ArcSegment)item2).Size;
					val7.IsLargeArc = ((ArcSegment)item2).IsLargeArc;
					val7.RotationAngle = ((ArcSegment)item2).RotationAngle;
					val3 = (PathSegment)(object)val7;
				}
				else if (item2 is PolyLineSegment)
				{
					PolyLineSegment val8 = new PolyLineSegment();
					foreach (Point item3 in (PresentationFrameworkCollection<Point>)(object)((PolyLineSegment)item2).Points)
					{
						Point val9 = item3;
						((PresentationFrameworkCollection<Point>)(object)val8.Points).Add(val9);
					}
					val3 = (PathSegment)(object)val8;
				}
				if (val3 != null)
				{
					((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Add(val3);
				}
			}
			((PresentationFrameworkCollection<PathFigure>)(object)val.Figures).Add(val2);
		}
		return val;
	}
}
