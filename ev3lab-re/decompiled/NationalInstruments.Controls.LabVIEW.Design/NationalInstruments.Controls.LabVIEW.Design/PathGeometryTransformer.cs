using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace NationalInstruments.Controls.LabVIEW.Design;

public class PathGeometryTransformer : BasePathVisitor
{
	private GeneralTransform _transform;

	public void Transform(PathGeometry geometry, GeneralTransform transform)
	{
		_transform = transform;
		BasePathVisitorTraverser basePathVisitorTraverser = new BasePathVisitorTraverser(this);
		basePathVisitorTraverser.Accept(geometry);
	}

	public override void Visit(PolyLineSegment segment)
	{
		Point[] enumeration = ((IEnumerable<Point>)segment.Points).Select((Point point) =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			return _transform.Transform(point);
		}).ToArray();
		((PresentationFrameworkCollection<Point>)(object)segment.Points).Clear();
		((ICollection<Point>)segment.Points).AddRange(enumeration);
	}

	public override void Visit(LineSegment segment)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		segment.Point = _transform.Transform(segment.Point);
	}

	public override void Visit(QuadraticBezierSegment segment)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		segment.Point1 = _transform.Transform(segment.Point1);
		segment.Point2 = _transform.Transform(segment.Point2);
	}

	public override void Visit(BezierSegment segment)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		segment.Point1 = _transform.Transform(segment.Point1);
		segment.Point2 = _transform.Transform(segment.Point2);
		segment.Point3 = _transform.Transform(segment.Point3);
	}

	public override void Visit(ArcSegment segment)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		segment.Point = _transform.Transform(segment.Point);
	}

	public override void Visit(PathFigure figure)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		figure.StartPoint = _transform.Transform(figure.StartPoint);
	}
}
