using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace NationalInstruments.Controls.LabVIEW.Design;

public class PathGeometryReverser : BasePathVisitor
{
	private Stack<Point> _points;

	private bool _building;

	public void Reverse(PathGeometry geometry)
	{
		BasePathVisitorTraverser basePathVisitorTraverser = new BasePathVisitorTraverser(this);
		_points = new Stack<Point>();
		_building = true;
		basePathVisitorTraverser.Accept(geometry);
		_building = false;
		basePathVisitorTraverser.Accept(geometry);
	}

	public override void Visit(PathFigure figure)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (_building)
		{
			_points.Push(figure.StartPoint);
		}
		else
		{
			figure.StartPoint = _points.Pop();
		}
	}

	public override void Visit(PolyLineSegment segment)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (_building)
		{
			((IEnumerable<Point>)segment.Points).ForEach((Point point) =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				_points.Push(point);
			});
			return;
		}
		for (int num = 0; num < ((PresentationFrameworkCollection<Point>)(object)segment.Points).Count; num++)
		{
			((PresentationFrameworkCollection<Point>)(object)segment.Points)[num] = _points.Pop();
		}
	}

	public override void Visit(LineSegment segment)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (_building)
		{
			_points.Push(segment.Point);
		}
		else
		{
			segment.Point = _points.Pop();
		}
	}

	public override void Visit(QuadraticBezierSegment segment)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (_building)
		{
			_points.Push(segment.Point1);
			_points.Push(segment.Point2);
		}
		else
		{
			segment.Point1 = _points.Pop();
			segment.Point2 = _points.Pop();
		}
	}

	public override void Visit(BezierSegment segment)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (_building)
		{
			_points.Push(segment.Point1);
			_points.Push(segment.Point2);
			_points.Push(segment.Point3);
		}
		else
		{
			segment.Point1 = _points.Pop();
			segment.Point2 = _points.Pop();
			segment.Point3 = _points.Pop();
		}
	}

	public override void Visit(ArcSegment segment)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (_building)
		{
			_points.Push(segment.Point);
			return;
		}
		segment.SweepDirection = (((int)segment.SweepDirection != 1) ? SweepDirection.Clockwise : SweepDirection.Counterclockwise);
		segment.Point = _points.Pop();
	}
}
