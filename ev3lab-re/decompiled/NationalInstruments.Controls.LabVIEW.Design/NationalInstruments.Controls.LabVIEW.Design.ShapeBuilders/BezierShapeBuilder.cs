using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.ShapeBuilders;

public class BezierShapeBuilder : ShapeBuilderBase
{
	private Point _lastPoint;

	private Point _lastPoint2;

	private Point _lastPoint3;

	private Point _endPoint;

	private Polyline _rubberLine;

	private Path _rubberCurve;

	private BezierBuildStates _state;

	private Point _lastGeometryOrigin;

	public BezierShapeBuilder(XamlElement el)
		: base(el)
	{
		ShapeType = null;
		ShapeName = "Bezier";
		_state = BezierBuildStates.Start;
	}

	public override string GetHelperText()
	{
		return ShapeBuilderText.BezierHelperText;
	}

	public override void BeginShape(Point position)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected Obj, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Expected Obj, but got Unknown
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Expected Obj, but got Unknown
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Expected Obj, but got Unknown
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Expected Obj, but got Unknown
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Expected Obj, but got Unknown
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Expected Obj, but got Unknown
		//IL_0408: Unknown result type (might be due to invalid IL or missing references)
		//IL_043a: Unknown result type (might be due to invalid IL or missing references)
		//IL_045b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Expected Obj, but got Unknown
		//IL_04fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0567: Unknown result type (might be due to invalid IL or missing references)
		//IL_0571: Expected Obj, but got Unknown
		//IL_0592: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b5: Unknown result type (might be due to invalid IL or missing references)
		Host.CompositionContainer.GetExportedValue<XamlElementFactory>();
		if (_state == BezierBuildStates.Start)
		{
			Drawing = true;
			BeginNewShape(typeof(Path));
			InitialPoint = position;
			_lastGeometryOrigin = position;
			PathGeometry val = new PathGeometry();
			PathFigureCollection val2 = new PathFigureCollection();
			PathFigure val3 = new PathFigure();
			val3.StartPoint = new Point(0.0, 0.0);
			LineSegment val4 = new LineSegment();
			val4.Point = val3.StartPoint;
			_lastPoint = position;
			PathSegmentCollection segments = val3.Segments;
			((PresentationFrameworkCollection<PathSegment>)(object)segments).Add((PathSegment)(object)val4);
			((PresentationFrameworkCollection<PathFigure>)(object)val2).Add(val3);
			val.Figures = val2;
			using (IActiveTransaction activeTransaction = CurrentShapeElement.TransactionManager.BeginTransaction("Setup shape", TransactionPurpose.NonUser))
			{
				CurrentShapeElement.SetValueProperty(ShapeBuilderBase.DataIdentifier, val);
				InitializeCommonProperties();
				activeTransaction.Commit();
			}
			_rubberLine = new Polyline();
			PointCollection points = _rubberLine.Points;
			Point initialPoint = InitialPoint;
			double x = initialPoint.X;
			Point initialPoint2 = InitialPoint;
			((PresentationFrameworkCollection<Point>)(object)points).Add(new Point(x, initialPoint2.Y));
			_state = BezierBuildStates.Line;
		}
		else if (_state == BezierBuildStates.Line)
		{
			if (_rubberLine != null)
			{
				Point val5 = ((PresentationFrameworkCollection<Point>)(object)_rubberLine.Points)[((PresentationFrameworkCollection<Point>)(object)_rubberLine.Points).Count - 1];
				PathGeometry pg = (PathGeometry)CurrentShapeElement.GetValueProperty(ShapeBuilderBase.DataIdentifier);
				PathGeometry val6 = ShapeBuilderBase.CopyPathGeometry(pg);
				PathFigureCollection figures = val6.Figures;
				PathFigure val7 = ((PresentationFrameworkCollection<PathFigure>)(object)figures)[0];
				LineSegment val8 = new LineSegment();
				val8.Point = new Point(val5.X - _lastGeometryOrigin.X, val5.Y - _lastGeometryOrigin.Y);
				((PresentationFrameworkCollection<PathSegment>)(object)val7.Segments).RemoveAt(((PresentationFrameworkCollection<PathSegment>)(object)val7.Segments).Count - 1);
				((PresentationFrameworkCollection<PathSegment>)(object)val7.Segments).Add((PathSegment)(object)val8);
				using (IActiveTransaction activeTransaction2 = CurrentShapeElement.TransactionManager.BeginTransaction("Update poly bezier line", TransactionPurpose.NonUser))
				{
					CurrentShapeElement.SetValueProperty(ShapeBuilderBase.DataIdentifier, val6);
					activeTransaction2.Commit();
				}
				if (_rubberLine != null)
				{
					((PresentationFrameworkCollection<UIElement>)(object)Panel.Children).Remove((UIElement)(object)_rubberLine);
					_rubberLine = null;
				}
				_state = BezierBuildStates.QuadraticBezier;
				_lastPoint2 = position;
				CreateRubberQuadraticBezier(_lastPoint, position, position);
			}
		}
		else if (_state == BezierBuildStates.QuadraticBezier)
		{
			PathGeometry pg2 = (PathGeometry)CurrentShapeElement.GetValueProperty(ShapeBuilderBase.DataIdentifier);
			PathGeometry val9 = ShapeBuilderBase.CopyPathGeometry(pg2);
			PathFigureCollection figures2 = val9.Figures;
			PathFigure val10 = ((PresentationFrameworkCollection<PathFigure>)(object)figures2)[0];
			PathSegmentCollection segments2 = val10.Segments;
			QuadraticBezierSegment val11 = new QuadraticBezierSegment();
			val11.Point1 = new Point(position.X - _lastGeometryOrigin.X, position.Y - _lastGeometryOrigin.Y);
			PathSegment val12 = ((PresentationFrameworkCollection<PathSegment>)(object)segments2)[((PresentationFrameworkCollection<PathSegment>)(object)segments2).Count - 1];
			val11.Point2 = ((LineSegment)((val12 is LineSegment) ? val12 : null)).Point;
			((PresentationFrameworkCollection<PathSegment>)(object)segments2).RemoveAt(((PresentationFrameworkCollection<PathSegment>)(object)segments2).Count - 1);
			((PresentationFrameworkCollection<PathSegment>)(object)segments2).Add((PathSegment)(object)val11);
			using (IActiveTransaction activeTransaction3 = CurrentShapeElement.TransactionManager.BeginTransaction("Update poly bezier quad", TransactionPurpose.NonUser))
			{
				CurrentShapeElement.SetValueProperty(ShapeBuilderBase.DataIdentifier, val9);
				activeTransaction3.Commit();
			}
			_state = BezierBuildStates.Bezier;
			_lastPoint3 = position;
			CreateRubberBezier(_lastPoint, position, position, _lastPoint2);
		}
		else if (_state == BezierBuildStates.Bezier)
		{
			object valueProperty = CurrentShapeElement.GetValueProperty(ShapeBuilderBase.DataIdentifier);
			PathGeometry pg3 = (PathGeometry)((valueProperty is PathGeometry) ? valueProperty : null);
			PathGeometry val13 = ShapeBuilderBase.CopyPathGeometry(pg3);
			PathFigureCollection figures3 = val13.Figures;
			PathFigure val14 = ((PresentationFrameworkCollection<PathFigure>)(object)figures3)[0];
			PathSegmentCollection segments3 = val14.Segments;
			BezierSegment val15 = new BezierSegment();
			PathSegment val16 = ((PresentationFrameworkCollection<PathSegment>)(object)segments3)[((PresentationFrameworkCollection<PathSegment>)(object)segments3).Count - 1];
			val15.Point1 = ((QuadraticBezierSegment)((val16 is QuadraticBezierSegment) ? val16 : null)).Point1;
			val15.Point2 = new Point(position.X - _lastGeometryOrigin.X, position.Y - _lastGeometryOrigin.Y);
			PathSegment val17 = ((PresentationFrameworkCollection<PathSegment>)(object)segments3)[((PresentationFrameworkCollection<PathSegment>)(object)segments3).Count - 1];
			val15.Point3 = ((QuadraticBezierSegment)((val17 is QuadraticBezierSegment) ? val17 : null)).Point2;
			((PresentationFrameworkCollection<PathSegment>)(object)segments3).RemoveAt(((PresentationFrameworkCollection<PathSegment>)(object)segments3).Count - 1);
			((PresentationFrameworkCollection<PathSegment>)(object)segments3).Add((PathSegment)(object)val15);
			using (IActiveTransaction activeTransaction4 = CurrentShapeElement.TransactionManager.BeginTransaction("Update poly bezier", TransactionPurpose.NonUser))
			{
				CurrentShapeElement.SetValueProperty(ShapeBuilderBase.DataIdentifier, val13);
				activeTransaction4.Commit();
			}
			_state = BezierBuildStates.Line;
			LineSegment val18 = new LineSegment();
			val18.Point = new Point(_lastPoint2.X - _lastGeometryOrigin.X, _lastPoint2.Y - _lastGeometryOrigin.Y);
			_lastPoint.X = _lastPoint2.X;
			_lastPoint.Y = _lastPoint2.Y;
			((PresentationFrameworkCollection<PathSegment>)(object)val14.Segments).Add((PathSegment)(object)val18);
			if (_rubberCurve != null)
			{
				((PresentationFrameworkCollection<UIElement>)(object)Panel.Children).Remove((UIElement)(object)_rubberCurve);
				_rubberCurve = null;
			}
			_rubberLine = new Polyline();
			((PresentationFrameworkCollection<Point>)(object)_rubberLine.Points).Add(new Point(_lastPoint2.X, _lastPoint2.Y));
			((PresentationFrameworkCollection<Point>)(object)_rubberLine.Points).Add(new Point(position.X, position.Y));
		}
	}

	public override bool OnMouseUp(Point position)
	{
		return false;
	}

	public override void OnMouseMove(Point position)
	{
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Expected Obj, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		if (_state == BezierBuildStates.Line)
		{
			if (_rubberLine != null)
			{
				((PresentationFrameworkCollection<UIElement>)(object)Panel.Children).Remove((UIElement)(object)_rubberLine);
			}
			_rubberLine = new Polyline();
			((PresentationFrameworkCollection<Point>)(object)_rubberLine.Points).Add(_lastPoint);
			if (KeyboardHelpers.IsShiftKeyDown())
			{
				Point end = default;
				end.X = position.X - _lastPoint.X;
				end.Y = position.Y - _lastPoint.Y;
				position = GetNextPoint(end);
				position.X += _lastPoint.X;
				position.Y += _lastPoint.Y;
			}
			((PresentationFrameworkCollection<Point>)(object)_rubberLine.Points).Add(position);
			((Shape)_rubberLine).Stroke = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)160, (byte)208, (byte)220));
			((Shape)_rubberLine).StrokeThickness = DefaultStrokeThickness;
			((UIElement)_rubberLine).IsHitTestVisible = false;
			((PresentationFrameworkCollection<UIElement>)(object)Panel.Children).Add((UIElement)(object)_rubberLine);
		}
		else if (_state == BezierBuildStates.QuadraticBezier)
		{
			CreateRubberQuadraticBezier(_lastPoint, position, _lastPoint2);
		}
		else if (_state == BezierBuildStates.Bezier)
		{
			CreateRubberBezier(_lastPoint, _lastPoint3, position, _lastPoint2);
		}
	}

	public override bool EndShape()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Expected Obj, but got Unknown
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		object valueProperty = CurrentShapeElement.GetValueProperty(ShapeBuilderBase.DataIdentifier);
		PathGeometry val = (PathGeometry)((valueProperty is PathGeometry) ? valueProperty : null);
		PathFigureCollection figures = val.Figures;
		PathFigure val2 = ((PresentationFrameworkCollection<PathFigure>)(object)figures)[0];
		PathSegmentCollection segments = val2.Segments;
		bool flag = false;
		Drawing = false;
		PathEditingUtilities.CommonEndPathBuilding((PathModelElement)CurrentShapeElement, (UIElement)(object)Panel, _lastGeometryOrigin);
		if (ActiveTransaction != null)
		{
			ActiveTransaction.Commit();
			ActiveTransaction = null;
			if (_rubberLine != null)
			{
				((PresentationFrameworkCollection<UIElement>)(object)Panel.Children).Remove((UIElement)(object)_rubberLine);
			}
			if (_rubberCurve != null)
			{
				((PresentationFrameworkCollection<UIElement>)(object)Panel.Children).Remove((UIElement)(object)_rubberCurve);
			}
			PathSegment val3 = ((PresentationFrameworkCollection<PathSegment>)(object)segments)[((PresentationFrameworkCollection<PathSegment>)(object)segments).Count - 1];
			_endPoint = default;
			if (val3 is LineSegment)
			{
				_endPoint = ((LineSegment)val3).Point;
			}
			else if (val3 is BezierSegment)
			{
				_endPoint = ((BezierSegment)val3).Point3;
			}
			else if (val3 is QuadraticBezierSegment)
			{
				_endPoint = ((QuadraticBezierSegment)val3).Point2;
			}
			Path val4 = (Path)DesignerEditControl.GetDesigner((DependencyObject)(object)Panel).TryGetVisualForModel(CurrentShapeElement);
			_endPoint = ((GeneralTransform)((Shape)val4).GeometryTransform).Transform(_endPoint);
			_endPoint = ((UIElement)(object)val4).TransformToAncestor((UIElement)(object)Panel).Transform(_endPoint);
		}
		return true;
	}

	public override void ShapeFinished()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		CurrentShapeElement = (UIElementModel)ShapeJoinerHelper.PossiblyJoinShapes(CurrentShapeElement, Panel, InitialPoint, _endPoint);
		base.ShapeFinished();
	}

	public override void ContinueShape()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected Obj, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Expected Obj, but got Unknown
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		if (_state != BezierBuildStates.Line)
		{
			_state = BezierBuildStates.Line;
			object valueProperty = CurrentShapeElement.GetValueProperty(ShapeBuilderBase.DataIdentifier);
			PathGeometry pg = (PathGeometry)((valueProperty is PathGeometry) ? valueProperty : null);
			PathGeometry val = ShapeBuilderBase.CopyPathGeometry(pg);
			PathFigureCollection figures = val.Figures;
			PathFigure val2 = ((PresentationFrameworkCollection<PathFigure>)(object)figures)[0];
			PathSegmentCollection segments = val2.Segments;
			LineSegment val3 = new LineSegment();
			if (((PresentationFrameworkCollection<PathSegment>)(object)segments)[((PresentationFrameworkCollection<PathSegment>)(object)segments).Count - 1] is LineSegment)
			{
				PathSegment val4 = ((PresentationFrameworkCollection<PathSegment>)(object)segments)[((PresentationFrameworkCollection<PathSegment>)(object)segments).Count - 1];
				val3.Point = ((LineSegment)((val4 is LineSegment) ? val4 : null)).Point;
			}
			else if (((PresentationFrameworkCollection<PathSegment>)(object)segments)[((PresentationFrameworkCollection<PathSegment>)(object)segments).Count - 1] is QuadraticBezierSegment)
			{
				PathSegment val5 = ((PresentationFrameworkCollection<PathSegment>)(object)segments)[((PresentationFrameworkCollection<PathSegment>)(object)segments).Count - 1];
				val3.Point = ((QuadraticBezierSegment)((val5 is QuadraticBezierSegment) ? val5 : null)).Point2;
			}
			((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Add((PathSegment)(object)val3);
			using (IActiveTransaction activeTransaction = CurrentShapeElement.TransactionManager.BeginTransaction("Continue poly bezier", TransactionPurpose.NonUser))
			{
				CurrentShapeElement.SetValueProperty(ShapeBuilderBase.DataIdentifier, val);
				activeTransaction.Commit();
			}
			_lastPoint.X = _lastPoint2.X;
			_lastPoint.Y = _lastPoint2.Y;
			if (_rubberCurve != null)
			{
				((PresentationFrameworkCollection<UIElement>)(object)Panel.Children).Remove((UIElement)(object)_rubberCurve);
				_rubberCurve = null;
			}
			if (_rubberLine != null)
			{
				((PresentationFrameworkCollection<UIElement>)(object)Panel.Children).Remove((UIElement)(object)_rubberLine);
				_rubberLine = null;
			}
			_rubberLine = new Polyline();
			((PresentationFrameworkCollection<Point>)(object)_rubberLine.Points).Add(new Point(_lastPoint.X, _lastPoint.Y));
		}
	}

	public override bool CancelShape()
	{
		if (_rubberLine != null)
		{
			((PresentationFrameworkCollection<UIElement>)(object)Panel.Children).Remove((UIElement)(object)_rubberLine);
			_rubberLine = null;
		}
		if (_rubberCurve != null)
		{
			((PresentationFrameworkCollection<UIElement>)(object)Panel.Children).Remove((UIElement)(object)_rubberCurve);
			_rubberCurve = null;
		}
		return base.CancelShape();
	}

	private PathFigure SetupRubberCurve()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected Obj, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected Obj, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected Obj, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected Obj, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected Obj, but got Unknown
		if (_rubberCurve != null)
		{
			((PresentationFrameworkCollection<UIElement>)(object)Panel.Children).Remove((UIElement)(object)_rubberCurve);
		}
		_rubberCurve = new Path();
		((Shape)_rubberCurve).Stroke = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)160, (byte)208, (byte)220));
		((Shape)_rubberCurve).StrokeThickness = DefaultStrokeThickness;
		((UIElement)_rubberCurve).IsHitTestVisible = false;
		PathGeometry val = new PathGeometry();
		PathFigureCollection val2 = new PathFigureCollection();
		PathFigure val3 = new PathFigure();
		PathSegmentCollection segments = new PathSegmentCollection();
		val3.Segments = segments;
		((PresentationFrameworkCollection<PathFigure>)(object)val2).Add(val3);
		val.Figures = val2;
		_rubberCurve.Data = (Geometry)(object)val;
		((PresentationFrameworkCollection<UIElement>)(object)Panel.Children).Add((UIElement)(object)_rubberCurve);
		return val3;
	}

	private void CreateRubberQuadraticBezier(Point start, Point point1, Point point2)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		PathFigure val = SetupRubberCurve();
		val.StartPoint = new Point(start.X, start.Y);
		QuadraticBezierSegment val2 = new QuadraticBezierSegment();
		val2.Point1 = point1;
		val2.Point2 = point2;
		((PresentationFrameworkCollection<PathSegment>)(object)val.Segments).Add((PathSegment)(object)val2);
	}

	private void CreateRubberBezier(Point start, Point point1, Point point2, Point point3)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		PathFigure val = SetupRubberCurve();
		val.StartPoint = new Point(start.X, start.Y);
		BezierSegment val2 = new BezierSegment();
		val2.Point1 = point1;
		val2.Point2 = point2;
		val2.Point3 = point3;
		((PresentationFrameworkCollection<PathSegment>)(object)val.Segments).Add((PathSegment)(object)val2);
	}
}
