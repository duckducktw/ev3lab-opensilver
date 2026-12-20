using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.ShapeBuilders;

public class PolyCurveShapeBuilder : ShapeBuilderBase
{
	private Point _prevStartPoint;

	private Point _prevEndPoint;

	private BezierSegment _lastBezier;

	private Path _rubberBezierHolder;

	private BezierSegment _rubberBezier;

	private static Color _rubberBezierColor = Color.FromArgb(byte.MaxValue, (byte)160, (byte)208, (byte)220);

	private Point _lastGeometryOrigin;

	private bool _moved;

	public PolyCurveShapeBuilder(XamlElement el)
		: base(el)
	{
		ShapeType = null;
		ShapeName = "PolyCurve";
	}

	public override string GetHelperText()
	{
		return string.Empty;
	}

	public override void BeginShape(Point position)
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected Obj, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		Host.CompositionContainer.GetExportedValue<XamlElementFactory>();
		if (!Drawing)
		{
			BeginNewShape(typeof(Path));
			InitialPoint = position;
			_lastGeometryOrigin = position;
			PathGeometry val = new PathGeometry();
			PathFigureCollection val2 = new PathFigureCollection();
			PathFigure val3 = new PathFigure();
			val3.StartPoint = default;
			((PresentationFrameworkCollection<PathFigure>)(object)val2).Add(val3);
			val.Figures = val2;
			using IActiveTransaction activeTransaction = CurrentShapeElement.TransactionManager.BeginTransaction("Setup shape", TransactionPurpose.NonUser);
			CurrentShapeElement.SetValueProperty(ShapeBuilderBase.DataIdentifier, val);
			InitializeCommonProperties();
			activeTransaction.Commit();
		}
		else if (!position.Equals(_prevEndPoint))
		{
			position = _rubberBezier.Point3;
			AddBezier(_rubberBezier);
		}
		_prevStartPoint = _prevEndPoint;
		_prevEndPoint = position;
	}

	private void AddBezier(BezierSegment segment)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		PathGeometry pg = (PathGeometry)CurrentShapeElement.GetValueProperty(ShapeBuilderBase.DataIdentifier);
		PathGeometry val = ShapeBuilderBase.CopyPathGeometry(pg);
		PathFigureCollection figures = val.Figures;
		PathFigure val2 = ((PresentationFrameworkCollection<PathFigure>)(object)figures)[0];
		BezierSegment val3 = new BezierSegment();
		Point point = default;
		Point point2 = segment.Point1;
		point.X = point2.X - _lastGeometryOrigin.X;
		Point point3 = segment.Point1;
		point.Y = point3.Y - _lastGeometryOrigin.Y;
		Point point4 = default;
		Point point5 = segment.Point2;
		point4.X = point5.X - _lastGeometryOrigin.X;
		Point point6 = segment.Point2;
		point4.Y = point6.Y - _lastGeometryOrigin.Y;
		Point point7 = default;
		Point point8 = segment.Point3;
		point7.X = point8.X - _lastGeometryOrigin.X;
		Point point9 = segment.Point3;
		point7.Y = point9.Y - _lastGeometryOrigin.Y;
		val3.Point1 = point;
		val3.Point2 = point4;
		val3.Point3 = point7;
		_lastBezier = val3;
		((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Add((PathSegment)(object)val3);
		using IActiveTransaction activeTransaction = CurrentShapeElement.TransactionManager.BeginTransaction("Update curve", TransactionPurpose.NonUser);
		CurrentShapeElement.SetValueProperty(ShapeBuilderBase.DataIdentifier, val);
		activeTransaction.Commit();
	}

	public override bool OnMouseUp(Point position)
	{
		if (_rubberBezierHolder != null)
		{
			((PresentationFrameworkCollection<UIElement>)(object)Panel.Children).Remove((UIElement)(object)_rubberBezierHolder);
		}
		return false;
	}

	public override void OnMouseMove(Point position)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Expected Obj, but got Unknown
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Expected Obj, but got Unknown
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		if (Drawing)
		{
			_moved = true;
			if (_rubberBezierHolder != null)
			{
				((PresentationFrameworkCollection<UIElement>)(object)Panel.Children).Remove((UIElement)(object)_rubberBezierHolder);
			}
			_rubberBezier = new BezierSegment();
			_rubberBezierHolder = new Path();
			PathGeometry val = new PathGeometry();
			_rubberBezierHolder.Data = (Geometry)(object)val;
			PathFigureCollection val2 = new PathFigureCollection();
			PathFigure val3 = new PathFigure();
			((PresentationFrameworkCollection<PathFigure>)(object)val2).Add(val3);
			val.Figures = val2;
			((PresentationFrameworkCollection<PathSegment>)(object)val3.Segments).Add((PathSegment)(object)_rubberBezier);
			val3.StartPoint = _prevEndPoint;
			if (KeyboardHelpers.IsShiftKeyDown())
			{
				Point end = default;
				end.X = position.X - _prevEndPoint.X;
				end.Y = position.Y - _prevEndPoint.Y;
				position = GetNextPoint(end);
				position.X += _prevEndPoint.X;
				position.Y += _prevEndPoint.Y;
			}
			_rubberBezier.Point3 = position;
			_rubberBezier.Point2 = position;
			_rubberBezier.Point1 = _prevEndPoint;
			if (_lastBezier != null)
			{
				BezierSegment val4 = new BezierSegment();
				val4.Point3 = ConvertGeometryToPanel(_lastBezier.Point3);
				PathHelpers.SmoothBeziers(_prevStartPoint, val4, _rubberBezier);
				_lastBezier.Point2 = ConvertPanelToGeometry(val4.Point2);
			}
			((Shape)_rubberBezierHolder).Stroke = (Brush)new SolidColorBrush(_rubberBezierColor);
			((Shape)_rubberBezierHolder).StrokeThickness = DefaultStrokeThickness;
			((Shape)_rubberBezierHolder).StrokeEndLineCap = (PenLineCap)2;
			((Shape)_rubberBezierHolder).StrokeStartLineCap = (PenLineCap)2;
			((UIElement)_rubberBezierHolder).IsHitTestVisible = false;
			((PresentationFrameworkCollection<UIElement>)(object)Panel.Children).Add((UIElement)(object)_rubberBezierHolder);
		}
	}

	private Point ConvertGeometryToPanel(Point pt)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		return new Point(pt.X + _lastGeometryOrigin.X, pt.Y + _lastGeometryOrigin.Y);
	}

	private Point ConvertPanelToGeometry(Point pt)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		return new Point(pt.X - _lastGeometryOrigin.X, pt.Y - _lastGeometryOrigin.Y);
	}

	public override bool EndShape()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		Drawing = false;
		if (!_moved)
		{
			BezierSegment val = new BezierSegment();
			Point initialPoint = InitialPoint;
			double num = initialPoint.X + 1.0;
			Point initialPoint2 = InitialPoint;
			val.Point1 = new Point(num, initialPoint2.Y + 1.0);
			Point initialPoint3 = InitialPoint;
			double num2 = initialPoint3.X + 1.0;
			Point initialPoint4 = InitialPoint;
			val.Point2 = new Point(num2, initialPoint4.Y + 1.0);
			Point initialPoint5 = InitialPoint;
			double num3 = initialPoint5.X + 1.0;
			Point initialPoint6 = InitialPoint;
			val.Point3 = new Point(num3, initialPoint6.Y + 1.0);
			AddBezier(val);
		}
		if (_rubberBezierHolder != null)
		{
			((PresentationFrameworkCollection<UIElement>)(object)Panel.Children).Remove((UIElement)(object)_rubberBezierHolder);
		}
		PathEditingUtilities.CommonEndPathBuilding((PathModelElement)CurrentShapeElement, (UIElement)(object)Panel, _lastGeometryOrigin);
		if (ActiveTransaction != null)
		{
			ActiveTransaction.Commit();
			ActiveTransaction = null;
		}
		return true;
	}

	private Point GetEndPoint()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		double num = (double)CurrentShapeElement.GetValueProperty(PropertyIdentifier.CanvasLeft);
		double num2 = (double)CurrentShapeElement.GetValueProperty(PropertyIdentifier.CanvasTop);
		PathGeometry val = (PathGeometry)CurrentShapeElement.GetValueProperty(ShapeBuilderBase.DataIdentifier);
		PathFigureCollection figures = val.Figures;
		PathFigure val2 = ((PresentationFrameworkCollection<PathFigure>)(object)figures)[0];
		Point point = ((BezierSegment)((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments)[((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Count - 1]).Point3;
		point.X += num;
		point.Y += num2;
		return point;
	}

	public override void ShapeFinished()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		CurrentShapeElement = (UIElementModel)ShapeJoinerHelper.PossiblyJoinShapes(CurrentShapeElement, Panel, InitialPoint, GetEndPoint());
		base.ShapeFinished();
	}

	public static void PossiblyCloseShape(Panel parent, PathGeometry wireGeometry, bool smoothClose)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected Obj, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		PathFigureCollection figures = wireGeometry.Figures;
		PathFigure val = ((PresentationFrameworkCollection<PathFigure>)(object)figures)[0];
		Point startPoint = val.StartPoint;
		PathFigure val2 = ((PresentationFrameworkCollection<PathFigure>)(object)figures)[((PresentationFrameworkCollection<PathFigure>)(object)figures).Count - 1];
		if (((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Count <= 0)
		{
			return;
		}
		BezierSegment val3 = (BezierSegment)((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments)[((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Count - 1];
		Point point = val3.Point3;
		if (PathHelpers.Distance(startPoint, point) < ShapeJoinerHelper.GetProximity(parent))
		{
			_ = ((PresentationFrameworkCollection<PathFigure>)(object)figures)[0];
			BezierSegment cbs = (BezierSegment)((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments)[0];
			val3.Point3 = startPoint;
			val2.IsClosed = true;
			if (smoothClose)
			{
				PathHelpers.SmoothBeziers(startPoint, val3, cbs);
			}
		}
	}

	public override bool CancelShape()
	{
		if (_rubberBezierHolder != null)
		{
			((PresentationFrameworkCollection<UIElement>)(object)Panel.Children).Remove((UIElement)(object)_rubberBezierHolder);
		}
		return base.CancelShape();
	}

	static PolyCurveShapeBuilder()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
	}
}
