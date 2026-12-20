using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace NationalInstruments.Controls.LabVIEW.Design;

public class PathGeometryCloner : BasePathVisitor
{
	private PathGeometry _copiedGeometry;

	private PathFigure _copiedFigure;

	public PathGeometry Clone(PathGeometry geometry)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		_copiedGeometry = new PathGeometry();
		BasePathVisitorTraverser basePathVisitorTraverser = new BasePathVisitorTraverser(this);
		basePathVisitorTraverser.Accept(geometry);
		return _copiedGeometry;
	}

	public override void Visit(PathFigure figure)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		_copiedFigure = new PathFigure();
		_copiedFigure.StartPoint = figure.StartPoint;
		_copiedFigure.IsClosed = figure.IsClosed;
		_copiedFigure.IsFilled = figure.IsFilled;
		((PresentationFrameworkCollection<PathFigure>)(object)_copiedGeometry.Figures).Add(_copiedFigure);
	}

	public override void Visit(ArcSegment segment)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		ArcSegment val = new ArcSegment();
		val.Point = segment.Point;
		val.SweepDirection = segment.SweepDirection;
		val.Size = segment.Size;
		val.IsLargeArc = segment.IsLargeArc;
		val.RotationAngle = segment.RotationAngle;
		((PresentationFrameworkCollection<PathSegment>)(object)_copiedFigure.Segments).Add((PathSegment)(object)val);
	}

	public override void Visit(LineSegment segment)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		LineSegment val = new LineSegment();
		val.Point = segment.Point;
		((PresentationFrameworkCollection<PathSegment>)(object)_copiedFigure.Segments).Add((PathSegment)(object)val);
	}

	public override void Visit(PolyLineSegment segment)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		PolyLineSegment val = new PolyLineSegment();
		((ICollection<Point>)val.Points).AddRange((IEnumerable<Point>)segment.Points);
		((PresentationFrameworkCollection<PathSegment>)(object)_copiedFigure.Segments).Add((PathSegment)(object)val);
	}

	public override void Visit(QuadraticBezierSegment segment)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		QuadraticBezierSegment val = new QuadraticBezierSegment();
		val.Point1 = segment.Point1;
		val.Point2 = segment.Point2;
		((PresentationFrameworkCollection<PathSegment>)(object)_copiedFigure.Segments).Add((PathSegment)(object)val);
	}

	public override void Visit(BezierSegment segment)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		BezierSegment val = new BezierSegment();
		val.Point1 = segment.Point1;
		val.Point2 = segment.Point2;
		val.Point3 = segment.Point3;
		((PresentationFrameworkCollection<PathSegment>)(object)_copiedFigure.Segments).Add((PathSegment)(object)val);
	}
}
