using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.ShapeBuilders;

public class LineShapeBuilder : ShapeBuilderBase
{
	private Point _lastPoint;

	private Polyline _rubberLine;

	private bool _firstClick = true;

	private bool _moved;

	private Point _lastGeometryOrigin;

	public LineShapeBuilder(XamlElement el)
		: base(el)
	{
		ShapeType = typeof(Path);
		ShapeName = "Line";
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
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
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
			activeTransaction.Commit();
		}
		else
		{
			_firstClick = false;
		}
		_lastPoint = position;
	}

	private void CompleteLine(Point position)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		Point point = default;
		PathGeometry pg = (PathGeometry)CurrentShapeElement.GetValueProperty(ShapeBuilderBase.DataIdentifier);
		PathGeometry val = ShapeBuilderBase.CopyPathGeometry(pg);
		PathFigureCollection figures = val.Figures;
		PathFigure val2 = ((PresentationFrameworkCollection<PathFigure>)(object)figures)[0];
		point.X = position.X - _lastGeometryOrigin.X;
		point.Y = position.Y - _lastGeometryOrigin.Y;
		LineSegment val3 = new LineSegment();
		val3.Point = point;
		((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Add((PathSegment)(object)val3);
		using IActiveTransaction activeTransaction = CurrentShapeElement.TransactionManager.BeginTransaction("Update line", TransactionPurpose.NonUser);
		CurrentShapeElement.SetValueProperty(ShapeBuilderBase.DataIdentifier, val);
		activeTransaction.Commit();
	}

	public override bool OnMouseUp(Point position)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (!_firstClick)
		{
			if (_rubberLine != null)
			{
				position = ((PresentationFrameworkCollection<Point>)(object)_rubberLine.Points)[((PresentationFrameworkCollection<Point>)(object)_rubberLine.Points).Count - 1];
				((PresentationFrameworkCollection<UIElement>)(object)Panel.Children).Remove((UIElement)(object)_rubberLine);
				_rubberLine = null;
				CompleteLine(position);
			}
			EndShape();
			return true;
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
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		if (!_moved)
		{
			Point initialPoint = InitialPoint;
			double num = initialPoint.X + 1.0;
			Point initialPoint2 = InitialPoint;
			Point position = new Point(num, initialPoint2.Y + 1.0);
			CompleteLine(position);
		}
		if (_rubberLine != null)
		{
			Point position2 = ((PresentationFrameworkCollection<Point>)(object)_rubberLine.Points)[((PresentationFrameworkCollection<Point>)(object)_rubberLine.Points).Count - 1];
			((PresentationFrameworkCollection<UIElement>)(object)Panel.Children).Remove((UIElement)(object)_rubberLine);
			_rubberLine = null;
			CompleteLine(position2);
		}
		PathEditingUtilities.CommonEndPathBuilding((PathModelElement)CurrentShapeElement, (UIElement)(object)Panel, _lastGeometryOrigin);
		base.EndShape();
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
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		CurrentShapeElement = (UIElementModel)ShapeJoinerHelper.PossiblyJoinShapes(CurrentShapeElement, Panel, InitialPoint, GetEndPoint());
		base.ShapeFinished();
	}
}
