using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace NationalInstruments.Controls.LabVIEW.Design.ShapeBuilders;

public class FlattenedFigure
{
	private List<FlattenedSegment> _flattenedSegments;

	private PathFigure _figure;

	private Point[] _points;

	public FlattenedFigure(PathFigure figure)
	{
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Expected Obj, but got Unknown
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Expected Obj, but got Unknown
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		_figure = figure;
		_flattenedSegments = new List<FlattenedSegment>(((PresentationFrameworkCollection<PathSegment>)(object)figure.Segments).Count);
		int num = 1;
		for (int i = 0; i < ((PresentationFrameworkCollection<PathSegment>)(object)figure.Segments).Count; i++)
		{
			PathSegment val = ((PresentationFrameworkCollection<PathSegment>)(object)figure.Segments)[i];
			if (val is QuadraticBezierSegment)
			{
				_flattenedSegments.Add(new FlattenedSegment((QuadraticBezierSegment)(object)((val is QuadraticBezierSegment) ? val : null), PathHelpers.GetStartOfSegment(figure, i)));
			}
			else if (val is BezierSegment)
			{
				_flattenedSegments.Add(new FlattenedSegment((BezierSegment)(object)((val is BezierSegment) ? val : null), PathHelpers.GetStartOfSegment(figure, i)));
			}
			else if (val is LineSegment)
			{
				_flattenedSegments.Add(new FlattenedSegment((LineSegment)(object)((val is LineSegment) ? val : null), PathHelpers.GetStartOfSegment(figure, i)));
			}
			else
			{
				if (val is ArcSegment)
				{
					PathFigure val2 = PathHelpers.ConvertArcSegmentToBeziers((ArcSegment)(object)((val is ArcSegment) ? val : null), PathHelpers.GetStartOfSegment(figure, i));
					((PresentationFrameworkCollection<PathSegment>)(object)figure.Segments).RemoveAt(i);
					while (((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Count > 0)
					{
						PathSegment val3 = ((IEnumerable<PathSegment>)val2.Segments).Last();
						((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).RemoveAt(((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Count - 1);
						((PresentationFrameworkCollection<PathSegment>)(object)figure.Segments).Insert(i, val3);
					}
					i--;
					continue;
				}
				if (val is PolyLineSegment)
				{
					LineSegment val4 = new LineSegment();
					val4.Point = PathHelpers.GetEndOfSegment(val);
					_flattenedSegments.Add(new FlattenedSegment(val4, PathHelpers.GetStartOfSegment(figure, i)));
					for (int j = 0; j < ((PresentationFrameworkCollection<Point>)(object)((PolyLineSegment)((val is PolyLineSegment) ? val : null)).Points).Count - 1; j++)
					{
						val4 = new LineSegment();
						val4.Point = ((PresentationFrameworkCollection<Point>)(object)((PolyLineSegment)((val is PolyLineSegment) ? val : null)).Points)[j + 1];
						_flattenedSegments.Add(new FlattenedSegment(val4, ((PresentationFrameworkCollection<Point>)(object)((PolyLineSegment)((val is PolyLineSegment) ? val : null)).Points)[j]));
					}
				}
				else
				{
					if (!(val is PolyBezierSegment))
					{
						throw new ArgumentException("Unknown segment type");
					}
					_flattenedSegments.Add(new FlattenedSegment((PolyBezierSegment)(object)((val is PolyBezierSegment) ? val : null), PathHelpers.GetStartOfSegment(figure, i)));
				}
			}
			num += _flattenedSegments.Last().GetPoints().Length - 1;
		}
		_points = new Point[num];
		ref Point reference = ref _points[0];
		reference = figure.StartPoint;
		int num2 = 1;
		for (int k = 0; k < _flattenedSegments.Count; k++)
		{
			for (int l = 1; l < _flattenedSegments[k].GetPoints().Length; l++)
			{
				ref Point reference2 = ref _points[num2];
				reference2 = _flattenedSegments[k].GetPoints()[l];
				num2++;
			}
		}
	}

	public bool Contains(Point p)
	{
		int num = _points.Length;
		if (_points[0].X == _points[num - 1].X && _points[0].Y == _points[num - 1].Y)
		{
			num--;
		}
		bool flag = false;
		int num2 = 0;
		int num3 = num - 1;
		while (num2 < num)
		{
			if (_points[num2].Y > p.Y != _points[num3].Y > p.Y && p.X < (_points[num3].X - _points[num2].X) * (p.Y - _points[num2].Y) / (_points[num3].Y - _points[num2].Y) + _points[num2].X)
			{
				flag = !flag;
			}
			num3 = num2++;
		}
		return flag;
	}

	public PathFigure GetPathFigure()
	{
		return _figure;
	}

	public List<FlattenedSegment> GetFlattenedSegments()
	{
		return _flattenedSegments;
	}
}
