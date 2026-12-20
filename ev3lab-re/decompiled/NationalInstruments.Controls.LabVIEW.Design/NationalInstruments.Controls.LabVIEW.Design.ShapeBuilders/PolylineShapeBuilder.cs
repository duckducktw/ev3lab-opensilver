using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.ShapeBuilders;

public class PolylineShapeBuilder : ShapeBuilderBase
{
	private Point _lastPoint;

	private Polyline _rubberLine;

	private PathModelElement _modelElement;

	private Point _lastGeometryOrigin;

	private bool _moved;

	public PolylineShapeBuilder(XamlElement el)
		: base(el)
	{
		ShapeType = typeof(Path);
		ShapeName = "Polyline";
		_modelElement = CurrentShapeElement as PathModelElement;
	}

	public override string GetHelperText()
	{
		return string.Empty;
	}

	public override void BeginShape(Point position)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		if (!Drawing)
		{
			BeginNewShape(ShapeType);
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
			CurrentShapeElement.SetValueProperty(new PropertyIdentifier("Stretch"), (object)(Stretch)0);
			activeTransaction.Commit();
		}
		else if (_rubberLine != null)
		{
			position = ((PresentationFrameworkCollection<Point>)(object)_rubberLine.Points)[((PresentationFrameworkCollection<Point>)(object)_rubberLine.Points).Count - 1];
			((PresentationFrameworkCollection<UIElement>)(object)Panel.Children).Remove((UIElement)(object)_rubberLine);
			_rubberLine = null;
			AddSegment(position);
		}
		_lastPoint = position;
	}

	private void AddSegment(Point position)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		Point point = default;
		point.X = position.X - _lastGeometryOrigin.X;
		point.Y = position.Y - _lastGeometryOrigin.Y;
		PathGeometry pg = (PathGeometry)CurrentShapeElement.GetValueProperty(ShapeBuilderBase.DataIdentifier);
		PathGeometry val = ShapeBuilderBase.CopyPathGeometry(pg);
		PathFigureCollection figures = val.Figures;
		PathFigure val2 = ((PresentationFrameworkCollection<PathFigure>)(object)figures)[0];
		LineSegment val3 = new LineSegment();
		val3.Point = point;
		((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Add((PathSegment)(object)val3);
		if (((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Count > 1 && ShapeName == "Polygon")
		{
			val2.IsClosed = true;
		}
		using IActiveTransaction activeTransaction = CurrentShapeElement.TransactionManager.BeginTransaction("Update polyline", TransactionPurpose.NonUser);
		CurrentShapeElement.SetValueProperty(ShapeBuilderBase.DataIdentifier, val);
		activeTransaction.Commit();
	}

	public override bool OnMouseUp(Point position)
	{
		if (_rubberLine != null)
		{
			((PresentationFrameworkCollection<UIElement>)(object)Panel.Children).Remove((UIElement)(object)_rubberLine);
			_rubberLine = null;
		}
		return false;
	}

	public override bool CancelShape()
	{
		if (_rubberLine != null)
		{
			((PresentationFrameworkCollection<UIElement>)(object)Panel.Children).Remove((UIElement)(object)_rubberLine);
			_rubberLine = null;
		}
		return base.CancelShape();
	}

	public override void OnMouseMove(Point position)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected Obj, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected Obj, but got Unknown
		if (Drawing)
		{
			_moved = true;
			if (KeyboardHelpers.IsShiftKeyDown())
			{
				Point end = default;
				end.X = position.X - _lastPoint.X;
				end.Y = position.Y - _lastPoint.Y;
				position = GetNextPoint(end);
				position.X += _lastPoint.X;
				position.Y += _lastPoint.Y;
			}
			if (_rubberLine == null)
			{
				_rubberLine = new Polyline();
				((PresentationFrameworkCollection<Point>)(object)_rubberLine.Points).Add(_lastPoint);
				((PresentationFrameworkCollection<Point>)(object)_rubberLine.Points).Add(position);
				((Shape)_rubberLine).Stroke = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)160, (byte)208, (byte)220));
				((Shape)_rubberLine).StrokeThickness = DefaultStrokeThickness;
				((Shape)_rubberLine).StrokeEndLineCap = (PenLineCap)2;
				((Shape)_rubberLine).StrokeStartLineCap = (PenLineCap)2;
				((PresentationFrameworkCollection<UIElement>)(object)Panel.Children).Add((UIElement)(object)_rubberLine);
			}
			else
			{
				((PresentationFrameworkCollection<Point>)(object)_rubberLine.Points).RemoveAt(((PresentationFrameworkCollection<Point>)(object)_rubberLine.Points).Count - 1);
				((PresentationFrameworkCollection<Point>)(object)_rubberLine.Points).Add(position);
			}
		}
	}

	public override bool EndShape()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		Drawing = false;
		if (!_moved)
		{
			Point initialPoint = InitialPoint;
			double num = initialPoint.X + 1.0;
			Point initialPoint2 = InitialPoint;
			Point position = new Point(num, initialPoint2.Y + 1.0);
			AddSegment(position);
		}
		if (_rubberLine != null)
		{
			((PresentationFrameworkCollection<UIElement>)(object)Panel.Children).Remove((UIElement)(object)_rubberLine);
			_rubberLine = null;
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
		Point point = ((LineSegment)((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments)[((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Count - 1]).Point;
		point.X += num;
		point.Y += num2;
		return point;
	}

	public override void ShapeFinished()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (ShapeName != "Polygon")
		{
			CurrentShapeElement = (UIElementModel)ShapeJoinerHelper.PossiblyJoinShapes(CurrentShapeElement, Panel, InitialPoint, GetEndPoint());
		}
		base.ShapeFinished();
	}
}
