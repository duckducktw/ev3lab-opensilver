using System.Windows;
using System.Windows.Media;

namespace NationalInstruments.Controls.LabVIEW.Design.ShapeBuilders;

public class FlattenedSegment
{
	private PathSegment _originalSegment;

	private Point[] _points;

	public FlattenedSegment(LineSegment line, Point start)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		_originalSegment = (PathSegment)(object)line;
		_points = new Point[2]
		{
			start,
			PathHelpers.GetEndOfSegment((PathSegment)(object)line)
		};
	}

	public FlattenedSegment(BezierSegment bezier, Point start)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		_originalSegment = (PathSegment)(object)bezier;
		_points = PathHelpers.FlattenBezier(bezier, start, 10.0);
	}

	public FlattenedSegment(QuadraticBezierSegment bezier, Point start)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		_originalSegment = (PathSegment)(object)bezier;
		_points = PathHelpers.FlattenBezier(bezier, start, 10.0);
	}

	public FlattenedSegment(PolyBezierSegment polyBezier, Point start)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		_originalSegment = (PathSegment)(object)polyBezier;
		Point[] array = new Point[((PresentationFrameworkCollection<Point>)(object)polyBezier.Points).Count + 1];
		array[0] = start;
		for (int i = 0; i < ((PresentationFrameworkCollection<Point>)(object)polyBezier.Points).Count; i++)
		{
			ref Point reference = ref array[i + 1];
			reference = ((PresentationFrameworkCollection<Point>)(object)polyBezier.Points)[i];
		}
		_points = PathHelpers.FlattenBezier(array, 10.0);
	}

	public Point[] GetPoints()
	{
		return _points;
	}

	public PathSegment GetPathSegment()
	{
		return _originalSegment;
	}
}
