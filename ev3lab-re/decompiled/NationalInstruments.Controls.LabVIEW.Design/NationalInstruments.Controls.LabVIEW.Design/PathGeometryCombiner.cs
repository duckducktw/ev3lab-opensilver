using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace NationalInstruments.Controls.LabVIEW.Design;

public class PathGeometryCombiner : BasePathVisitor
{
	private PathFigure _figureToExtend;

	public void Combine(PathGeometry p1, PathGeometry p2)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		_figureToExtend = ((IEnumerable<PathFigure>)p1.Figures).LastOrDefault();
		if (_figureToExtend == null)
		{
			_figureToExtend = new PathFigure();
			((PresentationFrameworkCollection<PathFigure>)(object)p1.Figures).Add(_figureToExtend);
		}
		BasePathVisitorTraverser basePathVisitorTraverser = new BasePathVisitorTraverser(this);
		basePathVisitorTraverser.Accept(p2);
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
		((PresentationFrameworkCollection<PathSegment>)(object)_figureToExtend.Segments).Add((PathSegment)(object)val);
	}

	public override void Visit(LineSegment segment)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		LineSegment val = new LineSegment();
		val.Point = segment.Point;
		((PresentationFrameworkCollection<PathSegment>)(object)_figureToExtend.Segments).Add((PathSegment)(object)val);
	}

	public override void Visit(PolyLineSegment segment)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		PolyLineSegment val = new PolyLineSegment();
		((ICollection<Point>)val.Points).AddRange((IEnumerable<Point>)segment.Points);
		((PresentationFrameworkCollection<PathSegment>)(object)_figureToExtend.Segments).Add((PathSegment)(object)val);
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
		((PresentationFrameworkCollection<PathSegment>)(object)_figureToExtend.Segments).Add((PathSegment)(object)val);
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
		((PresentationFrameworkCollection<PathSegment>)(object)_figureToExtend.Segments).Add((PathSegment)(object)val);
	}
}
