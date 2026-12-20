using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Naming;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.ShapeBuilders;

public sealed class PathHelpers
{
	private enum AreaOP
	{
		UNION,
		SUBTRACTION,
		INTERSECTION
	}

	private class IndependentSegment
	{
		public Point Start
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		public Point End
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		public PathSegment Segment { get; set; }

		public IndependentSegment(int segIndex, PathFigure pf)
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			Segment = ((PresentationFrameworkCollection<PathSegment>)(object)pf.Segments)[segIndex];
			Start = GetStartOfSegment(pf, segIndex);
			End = GetEndOfSegment(Segment);
		}

		public void FlipSegment()
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			PathHelpers.FlipSegment(Segment, Start, End);
			Point start = Start;
			Start = End;
			End = start;
		}
	}

	private const double PivotLengthFraction = 0.2;

	private const int SegmentIsNotContainedByAnyOtherGeomProperty = 1;

	private const int SegmentIsContainedByAllOtherFigures = 2;

	private const double MinAngleChange = 0.05;

	private const double EllipseRatio = 0.225;

	private PathHelpers()
	{
	}

	public static Point ShiftPoint(Point p, double x, double y)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		return new Point(p.X + x, p.Y + y);
	}

	public static void ShiftSegment(PathSegment segment, double x, double y)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		if (segment is QuadraticBezierSegment)
		{
			Point point = ((QuadraticBezierSegment)segment).Point1;
			((QuadraticBezierSegment)segment).Point1 = ShiftPoint(point, x, y);
			point = ((QuadraticBezierSegment)segment).Point2;
			((QuadraticBezierSegment)segment).Point2 = ShiftPoint(point, x, y);
		}
		else if (segment is BezierSegment)
		{
			Point point = ((BezierSegment)segment).Point1;
			((BezierSegment)segment).Point1 = ShiftPoint(point, x, y);
			point = ((BezierSegment)segment).Point2;
			((BezierSegment)segment).Point2 = ShiftPoint(point, x, y);
			point = ((BezierSegment)segment).Point3;
			((BezierSegment)segment).Point3 = ShiftPoint(point, x, y);
		}
		else if (segment is LineSegment)
		{
			Point point = ((LineSegment)segment).Point;
			((LineSegment)segment).Point = ShiftPoint(point, x, y);
		}
		else
		{
			if (!(segment is ArcSegment))
			{
				throw new ArgumentException("Unknown segment type");
			}
			Point point = ((ArcSegment)segment).Point;
			((ArcSegment)segment).Point = ShiftPoint(point, x, y);
		}
	}

	public static void AddPointToPath(Path path, Point pointClicked, int figureIndex, int segmentIndex)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected Obj, but got Unknown
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected Obj, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Expected Obj, but got Unknown
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		Geometry data = path.Data;
		PathFigure val = ((PresentationFrameworkCollection<PathFigure>)(object)((PathGeometry)((data is PathGeometry) ? data : null)).Figures)[figureIndex];
		if (segmentIndex > ((PresentationFrameworkCollection<PathSegment>)(object)val.Segments).Count)
		{
			throw new ArgumentException("The segment index is out of bounds");
		}
		PathSegment val2 = ((PresentationFrameworkCollection<PathSegment>)(object)val.Segments)[segmentIndex];
		int num = segmentIndex;
		num++;
		if (val2 is QuadraticBezierSegment)
		{
			PathSegment[] array = Split(val2, GetStartOfSegment(val, segmentIndex), pointClicked);
			((PresentationFrameworkCollection<PathSegment>)(object)val.Segments)[segmentIndex] = array[0];
			((PresentationFrameworkCollection<PathSegment>)(object)val.Segments).Insert(num, array[1]);
			return;
		}
		if (val2 is BezierSegment)
		{
			PathSegment[] array2 = Split(val2, GetStartOfSegment(val, segmentIndex), pointClicked);
			((PresentationFrameworkCollection<PathSegment>)(object)val.Segments)[segmentIndex] = array2[0];
			((PresentationFrameworkCollection<PathSegment>)(object)val.Segments).Insert(num, array2[1]);
			return;
		}
		if (val2 is LineSegment)
		{
			LineSegment val3 = new LineSegment();
			val3.Point = ((LineSegment)((val2 is LineSegment) ? val2 : null)).Point;
			((LineSegment)((val2 is LineSegment) ? val2 : null)).Point = pointClicked;
			((PresentationFrameworkCollection<PathSegment>)(object)val.Segments).Insert(num, (PathSegment)(object)val3);
			return;
		}
		if (val2 is ArcSegment)
		{
			ArcSegment val4 = new ArcSegment();
			val4.IsLargeArc = ((ArcSegment)((val2 is ArcSegment) ? val2 : null)).IsLargeArc;
			val4.SweepDirection = ((ArcSegment)((val2 is ArcSegment) ? val2 : null)).SweepDirection;
			val4.Point = ((ArcSegment)((val2 is ArcSegment) ? val2 : null)).Point;
			((ArcSegment)((val2 is ArcSegment) ? val2 : null)).Point = pointClicked;
			((PresentationFrameworkCollection<PathSegment>)(object)val.Segments).Insert(num, (PathSegment)(object)val4);
			return;
		}
		if (val2 is PolyBezierSegment)
		{
			PolyBezierSegment val5 = new PolyBezierSegment();
			foreach (Point item in (PresentationFrameworkCollection<Point>)(object)((PolyBezierSegment)val2).Points)
			{
				((PresentationFrameworkCollection<Point>)(object)val5.Points).Add(item);
			}
			((PresentationFrameworkCollection<Point>)(object)val5.Points).Add(pointClicked);
			((PresentationFrameworkCollection<PathSegment>)(object)val.Segments).Insert(num, (PathSegment)(object)val5);
			return;
		}
		throw new ArgumentException("Unknown segment type");
	}

	public static void SmoothBeziers(Point startPoint, BezierSegment cbs1, BezierSegment cbs2)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		Point point = cbs2.Point3;
		Point point2 = default;
		Point point3 = default;
		Point point4 = cbs1.Point3;
		double x = point4.X;
		Point point5 = cbs1.Point3;
		double y = point5.Y;
		double d = Slope(startPoint, point);
		double num = Distance(startPoint, point);
		if (!double.IsNaN(d))
		{
			double num2 = Math.Atan(d);
			double num3 = num * 0.2;
			double value = num3 * Math.Sin(num2);
			double value2 = num3 * Math.Cos(num2);
			value = Math.Abs(value);
			value2 = Math.Abs(value2);
			if (startPoint.X < point.X)
			{
				point2.X = x - value2;
				point3.X = x + value2;
			}
			else
			{
				point2.X = x + value2;
				point3.X = x - value2;
			}
			if (startPoint.Y < point.Y)
			{
				point2.Y = y - value;
				point3.Y = y + value;
			}
			else
			{
				point2.Y = y + value;
				point3.Y = y - value;
			}
			cbs1.Point2 = point2;
			cbs2.Point1 = point3;
		}
	}

	public static void SmoothBeziers(Point startPoint, QuadraticBezierSegment qbs1, QuadraticBezierSegment qbs2)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		Point point = qbs2.Point2;
		Point point2 = default;
		Point point3 = default;
		Point point4 = qbs1.Point2;
		double x = point4.X;
		Point point5 = qbs1.Point2;
		double y = point5.Y;
		double d = Slope(startPoint, point);
		double num = Distance(startPoint, point);
		if (!double.IsNaN(d))
		{
			double num2 = Math.Atan(d);
			double num3 = num * 0.2;
			double value = num3 * Math.Sin(num2);
			double value2 = num3 * Math.Cos(num2);
			value = Math.Abs(value);
			value2 = Math.Abs(value2);
			if (startPoint.X < point.X)
			{
				point2.X = x - value2;
				point3.X = x + value2;
			}
			else
			{
				point2.X = x + value2;
				point3.X = x - value2;
			}
			if (startPoint.Y < point.Y)
			{
				point2.Y = y - value;
				point3.Y = y + value;
			}
			else
			{
				point2.Y = y + value;
				point3.Y = y - value;
			}
			qbs1.Point1 = point2;
			qbs2.Point1 = point3;
		}
	}

	public static double Distance(Point p1, Point p2)
	{
		return Math.Sqrt((p1.X - p2.X) * (p1.X - p2.X) + (p1.Y - p2.Y) * (p1.Y - p2.Y));
	}

	public static double Slope(Point p1, Point p2)
	{
		return (p1.Y - p2.Y) / (p1.X - p2.X);
	}

	public static PathSegment ClonePathSegment(PathSegment segment)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return CloneSegment(segment, new Point(0.0, 0.0));
	}

	public static Point GetEndOfSegment(PathSegment segment)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		if (segment is QuadraticBezierSegment)
		{
			return ((QuadraticBezierSegment)segment).Point2;
		}
		if (segment is BezierSegment)
		{
			return ((BezierSegment)segment).Point3;
		}
		if (segment is LineSegment)
		{
			return ((LineSegment)segment).Point;
		}
		if (segment is ArcSegment)
		{
			return ((ArcSegment)segment).Point;
		}
		if (segment is PolyLineSegment)
		{
			int num = ((PresentationFrameworkCollection<Point>)(object)((PolyLineSegment)segment).Points).Count - 1;
			return ((PresentationFrameworkCollection<Point>)(object)((PolyLineSegment)segment).Points)[num];
		}
		if (segment is PolyBezierSegment)
		{
			int num2 = ((PresentationFrameworkCollection<Point>)(object)((PolyBezierSegment)segment).Points).Count - 1;
			return ((PresentationFrameworkCollection<Point>)(object)((PolyBezierSegment)segment).Points)[num2];
		}
		throw new ArgumentException("Unknown segment type");
	}

	public static void SetEndOfSegment(PathSegment segment, Point p)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		if (segment is QuadraticBezierSegment)
		{
			((QuadraticBezierSegment)segment).Point2 = p;
			return;
		}
		if (segment is BezierSegment)
		{
			((BezierSegment)segment).Point3 = p;
			return;
		}
		if (segment is LineSegment)
		{
			((LineSegment)segment).Point = p;
			return;
		}
		if (segment is ArcSegment)
		{
			((ArcSegment)segment).Point = p;
			return;
		}
		if (segment is PolyLineSegment)
		{
			((PresentationFrameworkCollection<Point>)(object)((PolyLineSegment)segment).Points).Add(p);
			return;
		}
		if (segment is PolyBezierSegment)
		{
			((PresentationFrameworkCollection<Point>)(object)((PolyBezierSegment)segment).Points).Add(p);
			return;
		}
		throw new ArgumentException("Unknown segment type");
	}

	public static Point GetStartOfSegment(Path path, int segIndex)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		PathFigure pathFigure = GetPathFigure(path);
		if (segIndex <= 0)
		{
			return pathFigure.StartPoint;
		}
		return GetEndOfSegment(((PresentationFrameworkCollection<PathSegment>)(object)pathFigure.Segments)[segIndex - 1]);
	}

	public static Point GetStartOfSegment(PathFigure onpf, int segIndex)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		if (segIndex <= 0)
		{
			return onpf.StartPoint;
		}
		return GetEndOfSegment(((PresentationFrameworkCollection<PathSegment>)(object)onpf.Segments)[segIndex - 1]);
	}

	public static PathFigure GetPathFigure(Path path)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected Obj, but got Unknown
		PathGeometry val = null;
		if (path.Data is PathGeometry)
		{
			val = (PathGeometry)path.Data;
		}
		else if (path.Data is GeometryGroup)
		{
			GeometryGroup val2 = (GeometryGroup)path.Data;
			val = (PathGeometry)((IEnumerable<Geometry>)val2.Children).FirstOrDefault((Geometry o) => o is PathGeometry);
		}
		PathFigureCollection figures = val.Figures;
		if (((PresentationFrameworkCollection<PathFigure>)(object)figures).Count == 0)
		{
			throw new ArgumentException("empty path");
		}
		return ((PresentationFrameworkCollection<PathFigure>)(object)figures)[0];
	}

	public static PathGeometry GetPathGeometry(Path path)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected Obj, but got Unknown
		PathGeometry result = null;
		if (path.Data is PathGeometry)
		{
			result = (PathGeometry)path.Data;
		}
		else if (path.Data is GeometryGroup)
		{
			GeometryGroup val = (GeometryGroup)path.Data;
			result = (PathGeometry)((IEnumerable<Geometry>)val.Children).FirstOrDefault((Geometry o) => o is PathGeometry);
		}
		return result;
	}

	public static Point CartesianToPolar(Point p, Point newOrigin)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		p = new Point(p.X - newOrigin.X, p.Y - newOrigin.Y);
		double num = Math.Sqrt(p.X * p.X + p.Y * p.Y);
		double num2;
		if (p.X > 0.0)
		{
			if (p.Y < 0.0)
			{
				num2 = Math.Atan(p.Y / p.X) + Math.PI * 2.0;
				return new Point(num2, num);
			}
			num2 = Math.Atan(p.Y / p.X);
			return new Point(num2, num);
		}
		if (p.X < 0.0)
		{
			num2 = Math.Atan(p.Y / p.X) + Math.PI;
			return new Point(num2, num);
		}
		if (p.Y > 0.0)
		{
			num2 = Math.PI / 2.0;
			return new Point(num2, num);
		}
		if (p.Y < 0.0)
		{
			num2 = 4.71238898038469;
			return new Point(num2, num);
		}
		num2 = 0.0;
		return new Point(num2, num);
	}

	public static Point PolarToCartesian(double angle, double radius, Point origin)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		double num = radius * Math.Sin(angle);
		double num2 = radius * Math.Cos(angle);
		return new Point(origin.X + num2, origin.Y + num);
	}

	public static int PathSegmentContainsPoint(PathSegment segment, Point p)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		if (segment is LineSegment)
		{
			if (p.Equals(((LineSegment)((segment is LineSegment) ? segment : null)).Point))
			{
				return 1;
			}
		}
		else if (segment is ArcSegment)
		{
			if (p.Equals(((ArcSegment)((segment is ArcSegment) ? segment : null)).Point))
			{
				return 1;
			}
		}
		else if (segment is QuadraticBezierSegment)
		{
			if (p.Equals(((QuadraticBezierSegment)((segment is QuadraticBezierSegment) ? segment : null)).Point1))
			{
				return 1;
			}
			if (p.Equals(((QuadraticBezierSegment)((segment is QuadraticBezierSegment) ? segment : null)).Point2))
			{
				return 2;
			}
		}
		else if (segment is BezierSegment)
		{
			if (p.Equals(((BezierSegment)((segment is BezierSegment) ? segment : null)).Point1))
			{
				return 1;
			}
			if (p.Equals(((BezierSegment)((segment is BezierSegment) ? segment : null)).Point2))
			{
				return 2;
			}
			if (p.Equals(((BezierSegment)((segment is BezierSegment) ? segment : null)).Point3))
			{
				return 3;
			}
		}
		else if (segment is PolyLineSegment)
		{
			int num = 1;
			foreach (Point item in (PresentationFrameworkCollection<Point>)(object)((PolyLineSegment)((segment is PolyLineSegment) ? segment : null)).Points)
			{
				if (p.Equals(item))
				{
					return num;
				}
				num++;
			}
		}
		return -1;
	}

	public static void UnionArea(DependencyObject el)
	{
		AreaOperation(el, AreaOP.UNION);
	}

	public static void SubtractArea(DependencyObject el)
	{
		AreaOperation(el, AreaOP.SUBTRACTION);
	}

	public static void IntersectArea(DependencyObject el)
	{
		AreaOperation(el, AreaOP.INTERSECTION);
	}

	private static DoubleCollection CopyCollection(DoubleCollection collection)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		if (collection == null)
		{
			return null;
		}
		DoubleCollection val = new DoubleCollection();
		((ICollection<double>)val).AddRange((IEnumerable<double>)collection);
		return val;
	}

	public static void UnionAreaOnSelection(IEnumerable<FrameworkElement> selectionList)
	{
		AreaOperationOnElements(selectionList, AreaOP.UNION);
	}

	public static void SubtractAreaOnSelection(IEnumerable<FrameworkElement> selectionList)
	{
		AreaOperationOnElements(selectionList, AreaOP.SUBTRACTION);
	}

	public static void IntersectAreaOnSelection(IEnumerable<FrameworkElement> selectionList)
	{
		AreaOperationOnElements(selectionList, AreaOP.INTERSECTION);
	}

	private static void AreaOperation(DependencyObject el, AreaOP areaOP)
	{
		DocumentEditSite editSite = DocumentEditSite.GetEditSite(el);
		IUserInterface exportedValue = editSite.Host.CompositionContainer.GetExportedValue<IUserInterface>();
		IEnumerable<FrameworkElement> enumerable = exportedValue.ActiveSelection.Select((IDesignerItem item) => item.View);
		if (enumerable.Any())
		{
			AreaOperationOnElements(enumerable, areaOP);
		}
	}

	private static void AreaOperationOnElements(IEnumerable<FrameworkElement> selectionList, AreaOP areaOP)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected Obj, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Expected Obj, but got Unknown
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Expected Obj, but got Unknown
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Expected Obj, but got Unknown
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Expected Obj, but got Unknown
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0501: Expected Obj, but got Unknown
		//IL_05a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ad: Expected Obj, but got Unknown
		//IL_05ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b4: Expected Obj, but got Unknown
		//IL_0826: Unknown result type (might be due to invalid IL or missing references)
		//IL_082b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0847: Unknown result type (might be due to invalid IL or missing references)
		//IL_084c: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cd: Expected Obj, but got Unknown
		//IL_05db: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0602: Unknown result type (might be due to invalid IL or missing references)
		//IL_06dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_070d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0725: Unknown result type (might be due to invalid IL or missing references)
		//IL_0755: Unknown result type (might be due to invalid IL or missing references)
		//IL_0635: Unknown result type (might be due to invalid IL or missing references)
		Brush value = (Brush)new SolidColorBrush(Colors.White);
		double num = 1.0;
		Brush value2 = (Brush)new SolidColorBrush(Colors.Black);
		DoubleCollection value3 = null;
		PenLineCap val = (PenLineCap)0;
		double num2 = 0.0;
		PenLineCap val2 = (PenLineCap)0;
		PenLineJoin val3 = (PenLineJoin)1;
		double num3 = 0.0;
		PenLineCap val4 = (PenLineCap)0;
		double num4 = 1.0;
		foreach (FrameworkElement selection in selectionList)
		{
			Shape val5 = (Shape)(object)((selection is Shape) ? selection : null);
			if (val5 != null)
			{
				value = val5.Fill;
				num = ((UIElement)val5).Opacity;
				value2 = val5.Stroke;
				value3 = CopyCollection(val5.StrokeDashArray);
				val = val5.StrokeDashCap;
				num2 = val5.StrokeDashOffset;
				val2 = val5.StrokeEndLineCap;
				val3 = val5.StrokeLineJoin;
				num3 = val5.StrokeMiterLimit;
				val4 = val5.StrokeStartLineCap;
				num4 = val5.StrokeThickness;
				break;
			}
			if (selection is LVArc || selection is Panel)
			{
				LVArc lVArc = ArcOrPanelAsArc(selection);
				if (lVArc != null)
				{
					value = lVArc.Fill;
					num = ((UIElement)lVArc).Opacity;
					value2 = lVArc.Stroke;
					value3 = CopyCollection(lVArc.StrokeDashArray);
					val = lVArc.StrokeDashCap;
					num2 = lVArc.StrokeDashOffset;
					val2 = lVArc.StrokeEndLineCap;
					val3 = lVArc.StrokeLineJoin;
					num3 = lVArc.StrokeMiterLimit;
					val4 = lVArc.StrokeStartLineCap;
					num4 = lVArc.StrokeThickness;
					break;
				}
			}
		}
		List<PathGeometry> list = new List<PathGeometry>();
		foreach (FrameworkElement selection2 in selectionList)
		{
			Point geometryOrigin = GetGeometryOrigin(selection2);
			PathGeometry val6 = null;
			if (selection2 is Path)
			{
				Geometry data = ((Path)((selection2 is Path) ? selection2 : null)).Data;
				val6 = (PathGeometry)(object)((data is PathGeometry) ? data : null);
				if (((Shape)((selection2 is Path) ? selection2 : null)).GeometryTransform != null)
				{
					ApplyTransform(val6, (GeneralTransform)(object)((Shape)((selection2 is Path) ? selection2 : null)).GeometryTransform);
				}
			}
			else if (selection2 is LVArc)
			{
				Geometry data2 = (selection2 as LVArc).Data;
				val6 = (PathGeometry)(object)((data2 is PathGeometry) ? data2 : null);
			}
			else if (selection2 is Ellipse)
			{
				PathFigure val7 = ConvertEllipseToBeziers(((selection2 is Ellipse) ? selection2 : null).ActualWidth, ((selection2 is Ellipse) ? selection2 : null).ActualHeight);
				val6 = new PathGeometry();
				((PresentationFrameworkCollection<PathFigure>)(object)val6.Figures).Add(val7);
			}
			else if (selection2 is Panel)
			{
				foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)((selection2 is Panel) ? selection2 : null)).Children)
				{
					if (item is LVArc)
					{
						geometryOrigin = GetGeometryOrigin((FrameworkElement)(object)(item as LVArc));
						Geometry data3 = (item as LVArc).Data;
						val6 = (PathGeometry)(object)((data3 is PathGeometry) ? data3 : null);
					}
				}
			}
			else if (selection2 is Rectangle)
			{
				PathFigure val8 = ConvertRectangleToFigure((Rectangle)(object)((selection2 is Rectangle) ? selection2 : null));
				val6 = new PathGeometry();
				((PresentationFrameworkCollection<PathFigure>)(object)val6.Figures).Add(val8);
			}
			if (val6 != null)
			{
				if (((Geometry)val6).Transform != null)
				{
					ApplyTransform(val6, (GeneralTransform)(object)((Geometry)val6).Transform);
				}
				if (((UIElement)selection2).RenderTransform != null)
				{
					ApplyTransform(val6, (GeneralTransform)(object)((UIElement)selection2).RenderTransform);
				}
				PathGeometry val9 = new PathGeometry();
				for (int i = 0; i < ((PresentationFrameworkCollection<PathFigure>)(object)val6.Figures).Count; i++)
				{
					((PresentationFrameworkCollection<PathFigure>)(object)val9.Figures).Add(CloneFigure(((PresentationFrameworkCollection<PathFigure>)(object)val6.Figures)[i], new Point(geometryOrigin.X, geometryOrigin.Y)));
				}
				list.Add(val9);
			}
		}
		foreach (PathGeometry item2 in list)
		{
			foreach (PathFigure item3 in (PresentationFrameworkCollection<PathFigure>)(object)item2.Figures)
			{
				Point startPoint = item3.StartPoint;
				if (!startPoint.Equals(GetEndOfSegment(((IEnumerable<PathSegment>)item3.Segments).Last())))
				{
					LineSegment val10 = new LineSegment();
					val10.Point = item3.StartPoint;
					((PresentationFrameworkCollection<PathSegment>)(object)item3.Segments).Add((PathSegment)(object)val10);
				}
			}
		}
		List<FlattenedGeometry> list2 = new List<FlattenedGeometry>(list.Count);
		foreach (PathGeometry item4 in list)
		{
			list2.Add(new FlattenedGeometry(item4));
		}
		List<PathFigure> list3;
		switch (areaOP)
		{
		case AreaOP.INTERSECTION:
			list3 = Intersection(list2);
			break;
		case AreaOP.SUBTRACTION:
		{
			FlattenedGeometry geom = list2[0];
			list2.RemoveAt(0);
			list3 = Subtraction(geom, list2);
			break;
		}
		case AreaOP.UNION:
			list3 = Union(list2);
			break;
		default:
			throw new NotSupportedException("Unknown Area Operation: " + areaOP);
		}
		PathGeometry val11 = null;
		XamlElement xamlElement = null;
		Rect val12 = default;
		FrameworkElement val13 = selectionList.First();
		FrameworkElement visualElement = (FrameworkElement)val13.Parent;
		SelectionTool selectionTool = SelectionTool.GetSelectionTool((DependencyObject)(object)val13);
		XamlElement xamlElement2 = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)visualElement);
		XamlElementFactory exportedValue = xamlElement2.Host.CompositionContainer.GetExportedValue<XamlElementFactory>();
		ITransactionManager transactionManager = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)val13).TransactionManager;
		using (IActiveTransaction activeTransaction = transactionManager.BeginTransaction("Area Operation", TransactionPurpose.NonUser))
		{
			DeleteSelectedPathItems(selectionList, shouldShapesBeIncluded: true);
			if (list3.Count > 0)
			{
				using IActiveTransaction activeTransaction2 = transactionManager.BeginTransaction("Adding created path", TransactionPurpose.NonUser);
				xamlElement = exportedValue.FromType(typeof(Path), createProxiedObject: false, new object[0]);
				string uniqueName = (xamlElement2 as IQualifiedScope).GetUniqueName("Path");
				xamlElement.Name = new QualifiedName(uniqueName);
				val11 = new PathGeometry();
				PathGeometry val14 = new PathGeometry();
				for (int j = 0; j < list3.Count; j++)
				{
					((PresentationFrameworkCollection<PathFigure>)(object)val14.Figures).Add(CloneFigure(list3[j], new Point(0.0, 0.0)));
				}
				val12 = ((Geometry)val14).Bounds;
				for (int k = 0; k < list3.Count; k++)
				{
					PathFigure val15 = list3[k];
					if (((PresentationFrameworkCollection<PathSegment>)(object)val15.Segments).Count > 0)
					{
						PathFigure val16 = CloneFigure(val15, new Point(0.0 - val12.X, 0.0 - val12.Y));
						val16.IsFilled = true;
						((PresentationFrameworkCollection<PathFigure>)(object)val11.Figures).Add(val16);
					}
				}
				val11.FillRule = (FillRule)0;
				xamlElement.SetValueProperty(new PropertyIdentifier("Data"), val11, useTransactions: true);
				xamlElement.SetValueProperty(new PropertyIdentifier("Fill"), value);
				xamlElement.SetValueProperty(new PropertyIdentifier("Opacity"), num);
				xamlElement.SetValueProperty(new PropertyIdentifier("Stroke"), value2);
				xamlElement.SetValueProperty(new PropertyIdentifier("StrokeDashArray"), value3);
				xamlElement.SetValueProperty(new PropertyIdentifier("StrokeDashCap"), val);
				xamlElement.SetValueProperty(new PropertyIdentifier("StrokeDashOffset"), num2);
				xamlElement.SetValueProperty(new PropertyIdentifier("StrokeEndLineCap"), val2);
				xamlElement.SetValueProperty(new PropertyIdentifier("StrokeLineJoin"), val3);
				xamlElement.SetValueProperty(new PropertyIdentifier("StrokeMiterLimit"), num3);
				xamlElement.SetValueProperty(new PropertyIdentifier("StrokeStartLineCap"), val4);
				xamlElement.SetValueProperty(new PropertyIdentifier("StrokeThickness"), num4);
				xamlElement.SetValueProperty(new PropertyIdentifier("Left", typeof(Canvas)), val12.X);
				xamlElement.SetValueProperty(new PropertyIdentifier("Top", typeof(Canvas)), val12.Y);
				xamlElement.SetValueProperty(new PropertyIdentifier("Stretch"), (object)(Stretch)1);
				xamlElement2.Children.Add(xamlElement);
				activeTransaction2.Commit();
			}
			if (val11 != null)
			{
				using IActiveTransaction activeTransaction3 = xamlElement.TransactionManager.BeginTransaction("position new path", TransactionPurpose.NonUser);
				XamlElement xamlElement3 = xamlElement;
				PropertyIdentifier width = PropertyIdentifier.Width;
				Rect bounds = ((Geometry)val11).Bounds;
				xamlElement3.SetValueProperty(width, bounds.Width);
				XamlElement xamlElement4 = xamlElement;
				PropertyIdentifier height = PropertyIdentifier.Height;
				Rect bounds2 = ((Geometry)val11).Bounds;
				xamlElement4.SetValueProperty(height, bounds2.Height);
				(xamlElement2 as IChildPositioner).SetChildLeftPosition(xamlElement, val12.X);
				(xamlElement2 as IChildPositioner).SetChildTopPosition(xamlElement, val12.Y);
				activeTransaction3.Commit();
			}
			activeTransaction.Commit();
		}
		if (val11 != null)
		{
			selectionTool.SelectItem((FrameworkElement)xamlElement.ProxiedObject, deselectOthers: false);
		}
	}

	private static LVArc ArcOrPanelAsArc(FrameworkElement f)
	{
		if (f is LVArc)
		{
			return f as LVArc;
		}
		foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)((f is Panel) ? f : null)).Children)
		{
			if (item is LVArc)
			{
				return item as LVArc;
			}
		}
		return null;
	}

	public static void MakePath(DependencyObject el)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Expected Obj, but got Unknown
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Expected Obj, but got Unknown
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Expected Obj, but got Unknown
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Expected Obj, but got Unknown
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Expected Obj, but got Unknown
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		DocumentEditSite editSite = DocumentEditSite.GetEditSite(el);
		IUserInterface exportedValue = editSite.Host.CompositionContainer.GetExportedValue<IUserInterface>();
		IEnumerable<FrameworkElement> enumerable = exportedValue.ActiveSelection.Select((IDesignerItem item) => item.View);
		if (!enumerable.Any())
		{
			return;
		}
		List<PathFigure> list = new List<PathFigure>();
		foreach (FrameworkElement item in enumerable)
		{
			Point geometryOrigin = GetGeometryOrigin(item);
			PathGeometry val = null;
			if (item is Path)
			{
				Geometry data = ((Path)((item is Path) ? item : null)).Data;
				val = (PathGeometry)(object)((data is PathGeometry) ? data : null);
				if (((Shape)((item is Path) ? item : null)).GeometryTransform != null)
				{
					ApplyTransform(val, (GeneralTransform)(object)((Shape)((item is Path) ? item : null)).GeometryTransform);
				}
			}
			else if (item is LVArc)
			{
				Geometry data2 = (item as LVArc).Data;
				val = (PathGeometry)(object)((data2 is PathGeometry) ? data2 : null);
			}
			else if (item is Panel)
			{
				foreach (UIElement item2 in (PresentationFrameworkCollection<UIElement>)(object)((Panel)((item is Panel) ? item : null)).Children)
				{
					if (item2 is LVArc)
					{
						geometryOrigin = GetGeometryOrigin((FrameworkElement)(object)(item2 as LVArc));
						Geometry data3 = (item2 as LVArc).Data;
						val = (PathGeometry)(object)((data3 is PathGeometry) ? data3 : null);
					}
				}
			}
			if (val != null)
			{
				if (((Geometry)val).Transform != null)
				{
					ApplyTransform(val, (GeneralTransform)(object)((Geometry)val).Transform);
				}
				if (((UIElement)item).RenderTransform != null)
				{
					ApplyTransform(val, (GeneralTransform)(object)((UIElement)item).RenderTransform);
				}
				for (int num = 0; num < ((PresentationFrameworkCollection<PathFigure>)(object)val.Figures).Count; num++)
				{
					list.Add(CloneFigure(((PresentationFrameworkCollection<PathFigure>)(object)val.Figures)[num], new Point(geometryOrigin.X, geometryOrigin.Y)));
				}
			}
		}
		List<PathFigure> list2 = list;
		JoinFigures(list2);
		PathGeometry val2 = null;
		XamlElement xamlElement = null;
		Rect val3 = default;
		FrameworkElement val4 = enumerable.First();
		FrameworkElement visualElement = (FrameworkElement)val4.Parent;
		XamlElement xamlElement2 = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)visualElement);
		ITransactionManager transactionManager = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)val4).TransactionManager;
		using (IActiveTransaction activeTransaction = transactionManager.BeginTransaction("Make Path", TransactionPurpose.NonUser))
		{
			DeleteSelectedPathItems(enumerable, shouldShapesBeIncluded: false);
			if (list2.Count > 0)
			{
				using IActiveTransaction activeTransaction2 = transactionManager.BeginTransaction("Adding created path", TransactionPurpose.NonUser);
				XamlElementFactory exportedValue2 = editSite.Host.CompositionContainer.GetExportedValue<XamlElementFactory>();
				xamlElement = exportedValue2.FromType(typeof(Path), createProxiedObject: false, new object[0]);
				string uniqueName = (xamlElement2 as IQualifiedScope).GetUniqueName("Path");
				xamlElement.Name = new QualifiedName(uniqueName);
				val2 = new PathGeometry();
				PathGeometry val5 = new PathGeometry();
				for (int num2 = 0; num2 < list2.Count; num2++)
				{
					((PresentationFrameworkCollection<PathFigure>)(object)val5.Figures).Add(CloneFigure(list2[num2], new Point(0.0, 0.0)));
				}
				val3 = ((Geometry)val5).Bounds;
				for (int num3 = 0; num3 < list2.Count; num3++)
				{
					PathFigure val6 = list2[num3];
					if (((PresentationFrameworkCollection<PathSegment>)(object)val6.Segments).Count > 0)
					{
						PathFigure val7 = CloneFigure(val6, new Point(0.0 - val3.X, 0.0 - val3.Y));
						val7.IsFilled = true;
						((PresentationFrameworkCollection<PathFigure>)(object)val2.Figures).Add(val7);
					}
				}
				val2.FillRule = (FillRule)0;
				xamlElement.SetValueProperty(new PropertyIdentifier("Data"), val2, useTransactions: true);
				Brush value = (Brush)new SolidColorBrush(Colors.Black);
				xamlElement.SetValueProperty(new PropertyIdentifier("Stroke"), value);
				xamlElement.SetValueProperty(new PropertyIdentifier("StrokeThickness"), 1.0);
				xamlElement.SetValueProperty(new PropertyIdentifier("Fill"), (object)new SolidColorBrush(Colors.White));
				xamlElement.SetValueProperty(new PropertyIdentifier("Left", typeof(Canvas)), val3.X);
				xamlElement.SetValueProperty(new PropertyIdentifier("Top", typeof(Canvas)), val3.Y);
				xamlElement.SetValueProperty(new PropertyIdentifier("Stretch"), (object)(Stretch)1);
				xamlElement2.Children.Add(xamlElement);
				activeTransaction2.Commit();
			}
			activeTransaction.Commit();
		}
		if (val2 == null)
		{
			return;
		}
		using IActiveTransaction activeTransaction3 = xamlElement.TransactionManager.BeginTransaction("position new path", TransactionPurpose.NonUser);
		XamlElement xamlElement3 = xamlElement;
		PropertyIdentifier width = PropertyIdentifier.Width;
		Rect bounds = ((Geometry)val2).Bounds;
		xamlElement3.SetValueProperty(width, bounds.Width);
		XamlElement xamlElement4 = xamlElement;
		PropertyIdentifier height = PropertyIdentifier.Height;
		Rect bounds2 = ((Geometry)val2).Bounds;
		xamlElement4.SetValueProperty(height, bounds2.Height);
		(xamlElement2 as IChildPositioner).SetChildLeftPosition(xamlElement, val3.X);
		(xamlElement2 as IChildPositioner).SetChildTopPosition(xamlElement, val3.Y);
		activeTransaction3.Commit();
	}

	public static void ApplyTransform(PathGeometry geom, GeneralTransform t)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		foreach (PathFigure item in (PresentationFrameworkCollection<PathFigure>)(object)geom.Figures)
		{
			item.StartPoint = t.Transform(item.StartPoint);
			foreach (PathSegment item2 in (PresentationFrameworkCollection<PathSegment>)(object)item.Segments)
			{
				if (item2 is LineSegment)
				{
					((LineSegment)((item2 is LineSegment) ? item2 : null)).Point = t.Transform(((LineSegment)((item2 is LineSegment) ? item2 : null)).Point);
					continue;
				}
				if (item2 is BezierSegment)
				{
					((BezierSegment)((item2 is BezierSegment) ? item2 : null)).Point1 = t.Transform(((BezierSegment)((item2 is BezierSegment) ? item2 : null)).Point1);
					((BezierSegment)((item2 is BezierSegment) ? item2 : null)).Point2 = t.Transform(((BezierSegment)((item2 is BezierSegment) ? item2 : null)).Point2);
					((BezierSegment)((item2 is BezierSegment) ? item2 : null)).Point3 = t.Transform(((BezierSegment)((item2 is BezierSegment) ? item2 : null)).Point3);
					continue;
				}
				if (item2 is QuadraticBezierSegment)
				{
					((QuadraticBezierSegment)((item2 is QuadraticBezierSegment) ? item2 : null)).Point1 = t.Transform(((QuadraticBezierSegment)((item2 is QuadraticBezierSegment) ? item2 : null)).Point1);
					((QuadraticBezierSegment)((item2 is QuadraticBezierSegment) ? item2 : null)).Point2 = t.Transform(((QuadraticBezierSegment)((item2 is QuadraticBezierSegment) ? item2 : null)).Point2);
					continue;
				}
				if (item2 is ArcSegment)
				{
					((ArcSegment)((item2 is ArcSegment) ? item2 : null)).Point = t.Transform(((ArcSegment)((item2 is ArcSegment) ? item2 : null)).Point);
					continue;
				}
				throw new NotSupportedException("Unknown segment type in geometry: " + item2);
			}
		}
	}

	private static PathSegment MakeLineSegment(LineSegment ls, Point offset)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		LineSegment val = new LineSegment();
		Point point = ls.Point;
		double num = point.X + offset.X;
		Point point2 = ls.Point;
		val.Point = new Point(num, point2.Y + offset.Y);
		return (PathSegment)(object)val;
	}

	private static PathSegment MakeBezierSegment(BezierSegment bs, Point offset)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		BezierSegment val = new BezierSegment();
		Point point = bs.Point1;
		double num = point.X + offset.X;
		Point point2 = bs.Point1;
		val.Point1 = new Point(num, point2.Y + offset.Y);
		Point point3 = bs.Point2;
		double num2 = point3.X + offset.X;
		Point point4 = bs.Point2;
		val.Point2 = new Point(num2, point4.Y + offset.Y);
		Point point5 = bs.Point3;
		double num3 = point5.X + offset.X;
		Point point6 = bs.Point3;
		val.Point3 = new Point(num3, point6.Y + offset.Y);
		return (PathSegment)(object)val;
	}

	private static QuadraticBezierSegment MakeQuadraticBezierSegment(QuadraticBezierSegment qs, Point offset)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		QuadraticBezierSegment val = new QuadraticBezierSegment();
		Point point = qs.Point1;
		double num = point.X + offset.X;
		Point point2 = qs.Point1;
		val.Point1 = new Point(num, point2.Y + offset.Y);
		Point point3 = qs.Point2;
		double num2 = point3.X + offset.X;
		Point point4 = qs.Point2;
		val.Point2 = new Point(num2, point4.Y + offset.Y);
		return val;
	}

	private static ArcSegment MakeArcSegment(ArcSegment arcs, Point offset)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		ArcSegment val = new ArcSegment();
		Point point = arcs.Point;
		double num = point.X + offset.X;
		Point point2 = arcs.Point;
		val.Point = new Point(num, point2.Y + offset.Y);
		Size size = arcs.Size;
		double width = size.Width;
		Size size2 = arcs.Size;
		val.Size = new Size(width, size2.Height);
		val.IsLargeArc = arcs.IsLargeArc;
		val.SweepDirection = arcs.SweepDirection;
		val.RotationAngle = arcs.RotationAngle;
		return val;
	}

	private static PathSegment CloneSegment(PathSegment ps, Point offset)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected Obj, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected Obj, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected Obj, but got Unknown
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		if (ps is LineSegment)
		{
			return MakeLineSegment((LineSegment)(object)((ps is LineSegment) ? ps : null), offset);
		}
		if (ps is BezierSegment)
		{
			return MakeBezierSegment((BezierSegment)(object)((ps is BezierSegment) ? ps : null), offset);
		}
		if (ps is QuadraticBezierSegment)
		{
			return (PathSegment)(object)MakeQuadraticBezierSegment((QuadraticBezierSegment)(object)((ps is QuadraticBezierSegment) ? ps : null), offset);
		}
		if (ps is ArcSegment)
		{
			return (PathSegment)(object)MakeArcSegment((ArcSegment)(object)((ps is ArcSegment) ? ps : null), offset);
		}
		if (ps is PolyLineSegment)
		{
			PolyLineSegment val = new PolyLineSegment();
			{
				foreach (Point item in (PresentationFrameworkCollection<Point>)(object)((PolyLineSegment)ps).Points)
				{
					Point current = item;
					((PresentationFrameworkCollection<Point>)(object)val.Points).Add(new Point(current.X + offset.X, current.Y + offset.Y));
				}
				return (PathSegment)(object)val;
			}
		}
		if (ps is PolyBezierSegment)
		{
			PolyBezierSegment val2 = new PolyBezierSegment();
			{
				foreach (Point item2 in (PresentationFrameworkCollection<Point>)(object)((PolyBezierSegment)ps).Points)
				{
					Point current2 = item2;
					((PresentationFrameworkCollection<Point>)(object)val2.Points).Add(new Point(current2.X + offset.X, current2.Y + offset.Y));
				}
				return (PathSegment)(object)val2;
			}
		}
		if (ps is PolyQuadraticBezierSegment)
		{
			PolyQuadraticBezierSegment val3 = new PolyQuadraticBezierSegment();
			{
				foreach (Point item3 in (PresentationFrameworkCollection<Point>)(object)((PolyQuadraticBezierSegment)ps).Points)
				{
					Point current3 = item3;
					((PresentationFrameworkCollection<Point>)(object)val3.Points).Add(new Point(current3.X + offset.X, current3.Y + offset.Y));
				}
				return (PathSegment)(object)val3;
			}
		}
		throw new ArgumentException("Unknown segment type");
	}

	public static PathFigure CloneFigure(PathFigure figure, Point offset)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		PathFigure val = new PathFigure();
		Point startPoint = figure.StartPoint;
		double num = startPoint.X + offset.X;
		Point startPoint2 = figure.StartPoint;
		val.StartPoint = new Point(num, startPoint2.Y + offset.Y);
		val.IsClosed = figure.IsClosed;
		val.IsFilled = figure.IsFilled;
		foreach (PathSegment item in (PresentationFrameworkCollection<PathSegment>)(object)figure.Segments)
		{
			PathSegment val2 = CloneSegment(item, offset);
			if (val2 != null)
			{
				((PresentationFrameworkCollection<PathSegment>)(object)val.Segments).Add(val2);
			}
		}
		return val;
	}

	private static Point GetGeometryOrigin(FrameworkElement s)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Rect visualRect = UIHelpers.GetVisualRect((UIElement)(object)s, (FrameworkElement)(object)DesignerNodeHelpers.GetParentPanel((DependencyObject)(object)s));
		double left = visualRect.Left;
		double top = visualRect.Top;
		return new Point(left, top);
	}

	private static void DeleteSelectedPathItems(IEnumerable<FrameworkElement> selectionList, bool shouldShapesBeIncluded)
	{
		SelectionTool selectionTool = SelectionTool.GetSelectionTool((DependencyObject)(object)selectionList.First());
		bool flag;
		do
		{
			flag = false;
			int num = selectionTool.SelectedItems.Count();
			foreach (FrameworkElement item in selectionTool.SelectedItems.Select((IDesignerItem item) => item.View))
			{
				if (item is Path || item is LVArc || item is Ellipse || (item is Rectangle && shouldShapesBeIncluded))
				{
					continue;
				}
				bool flag2 = false;
				if (item is Panel)
				{
					foreach (UIElement item2 in (PresentationFrameworkCollection<UIElement>)(object)((Panel)((item is Panel) ? item : null)).Children)
					{
						if (item2 is LVArc)
						{
							flag2 = true;
						}
					}
				}
				if (!flag2)
				{
					selectionTool.DeselectItem(item);
					flag = true;
					if (selectionTool.SelectedItems.Count() != num - 1)
					{
						throw new ArgumentException("An item was deselected, but the selection size is still the same");
					}
					break;
				}
			}
		}
		while (flag);
		selectionTool.DeleteSelectedItems();
	}

	private static void JoinFigures(List<PathFigure> figures)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Expected Obj, but got Unknown
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected Obj, but got Unknown
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		int index = 0;
		bool flag = true;
		for (int i = 0; i < figures.Count; i++)
		{
			PathFigure val = figures[i];
			Point endOfSegment = GetEndOfSegment(((IEnumerable<PathSegment>)val.Segments).Last());
			Point startPoint = val.StartPoint;
			if (startPoint.Equals(endOfSegment) || val.IsClosed)
			{
				continue;
			}
			bool flag2 = false;
			double num = Distance(val.StartPoint, endOfSegment);
			for (int j = i + 1; j < figures.Count; j++)
			{
				PathFigure val2 = figures[j];
				Point endOfSegment2 = GetEndOfSegment(((IEnumerable<PathSegment>)val2.Segments).Last());
				Point startPoint2 = val2.StartPoint;
				if (!startPoint2.Equals(endOfSegment2))
				{
					double num2 = Distance(endOfSegment, val2.StartPoint);
					if (num2 < num)
					{
						flag2 = true;
						num = num2;
						index = j;
						flag = true;
					}
					num2 = Distance(endOfSegment, endOfSegment2);
					if (num2 < num)
					{
						flag2 = true;
						num = num2;
						index = j;
						flag = false;
					}
				}
			}
			if (flag2)
			{
				PathFigure val2 = figures[index];
				if (!flag)
				{
					FlipAllSegmentsOfFigure(val2);
				}
				LineSegment val3 = new LineSegment();
				val3.Point = val2.StartPoint;
				((PresentationFrameworkCollection<PathSegment>)(object)val.Segments).Add((PathSegment)(object)val3);
				while (((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Count > 0)
				{
					PathSegment val4 = ((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments)[0];
					((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).RemoveAt(0);
					((PresentationFrameworkCollection<PathSegment>)(object)val.Segments).Add(val4);
				}
				figures.RemoveAt(index);
				i--;
			}
			else
			{
				LineSegment val3 = new LineSegment();
				val3.Point = val.StartPoint;
				((PresentationFrameworkCollection<PathSegment>)(object)val.Segments).Add((PathSegment)(object)val3);
			}
		}
	}

	public static bool IsPointInsideGeometry(FlattenedGeometry geom, Point p)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		FlattenedFigure[] flattenedFigures = geom.GetFlattenedFigures();
		foreach (FlattenedFigure flattenedFigure in flattenedFigures)
		{
			if (flattenedFigure.Contains(p))
			{
				num++;
			}
		}
		return num % 2 != 0;
	}

	public static bool Intersects(Point line1Point1, Point line1Point2, Point line2Point1, Point line2Point2, ref Point intersection)
	{
		double num = (line1Point1.Y - line2Point1.Y) * (line2Point2.X - line2Point1.X) - (line1Point1.X - line2Point1.X) * (line2Point2.Y - line2Point1.Y);
		double num2 = (line1Point2.X - line1Point1.X) * (line2Point2.Y - line2Point1.Y) - (line1Point2.Y - line1Point1.Y) * (line2Point2.X - line2Point1.X);
		if (num2 == 0.0)
		{
			return false;
		}
		double num3 = num / num2;
		num = (line1Point1.Y - line2Point1.Y) * (line1Point2.X - line1Point1.X) - (line1Point1.X - line2Point1.X) * (line1Point2.Y - line1Point1.Y);
		double num4 = num / num2;
		if (num3 < 0.0 || num3 > 1.0 || num4 < 0.0 || num4 > 1.0)
		{
			return false;
		}
		intersection.X = line1Point1.X + num3 * (line1Point2.X - line1Point1.X);
		intersection.Y = line1Point1.Y + num3 * (line1Point2.Y - line1Point1.Y);
		return true;
	}

	private static PathFigure ConvertRectToFigure(Rect rect)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected Obj, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected Obj, but got Unknown
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected Obj, but got Unknown
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		PathFigure val = new PathFigure();
		val.StartPoint = new Point(rect.Left - 5.0, rect.Top - 5.0);
		LineSegment val2 = new LineSegment();
		val2.Point = new Point(rect.Right + 5.0, rect.Top - 5.0);
		((PresentationFrameworkCollection<PathSegment>)(object)val.Segments).Add((PathSegment)(object)val2);
		val2 = new LineSegment();
		val2.Point = new Point(rect.Right + 5.0, rect.Bottom + 5.0);
		((PresentationFrameworkCollection<PathSegment>)(object)val.Segments).Add((PathSegment)(object)val2);
		val2 = new LineSegment();
		val2.Point = new Point(rect.Left - 5.0, rect.Bottom + 5.0);
		((PresentationFrameworkCollection<PathSegment>)(object)val.Segments).Add((PathSegment)(object)val2);
		val2 = new LineSegment();
		val2.Point = new Point(rect.Left - 5.0, rect.Top - 5.0);
		((PresentationFrameworkCollection<PathSegment>)(object)val.Segments).Add((PathSegment)(object)val2);
		return val;
	}

	public static List<PathFigure> Subtraction(FlattenedGeometry geom, List<FlattenedGeometry> otherGeoms)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		List<PathFigure> list = Union(otherGeoms);
		PathGeometry val = new PathGeometry();
		foreach (PathFigure item2 in list)
		{
			((PresentationFrameworkCollection<PathFigure>)(object)val.Figures).Add(item2);
		}
		Rect bounds = ((Geometry)geom.GetPathGeometry()).Bounds;
		PathFigure val2 = ConvertRectToFigure(bounds);
		((PresentationFrameworkCollection<PathFigure>)(object)val.Figures).Add(val2);
		FlattenedGeometry item = new FlattenedGeometry(val);
		otherGeoms = new List<FlattenedGeometry>();
		otherGeoms.Add(item);
		otherGeoms.Add(geom);
		return Intersection(otherGeoms);
	}

	public static List<PathFigure> Intersection(List<FlattenedGeometry> geoms)
	{
		SplitGeomsAtIntersections(geoms);
		List<IndependentSegment> segments = GatherSegmentsWithProperty(geoms, 2);
		return CreateFigures(segments);
	}

	public static List<PathFigure> Union(List<FlattenedGeometry> geoms)
	{
		SplitGeomsAtIntersections(geoms);
		List<IndependentSegment> segments = GatherSegmentsWithProperty(geoms, 1);
		return CreateFigures(segments);
	}

	private static List<IndependentSegment> GatherSegmentsWithProperty(List<FlattenedGeometry> geoms, int propertyID)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		List<IndependentSegment> list = new List<IndependentSegment>();
		for (int i = 0; i < geoms.Count; i++)
		{
			FlattenedFigure[] flattenedFigures = geoms[i].GetFlattenedFigures();
			foreach (FlattenedFigure flattenedFigure in flattenedFigures)
			{
				for (int k = 0; k < ((PresentationFrameworkCollection<PathSegment>)(object)flattenedFigure.GetPathFigure().Segments).Count; k++)
				{
					bool flag = true;
					for (int l = 0; l < geoms.Count; l++)
					{
						if (l != i)
						{
							Point startOfSegment = GetStartOfSegment(flattenedFigure.GetPathFigure(), k);
							Point midOfSegment = GetMidOfSegment(((PresentationFrameworkCollection<PathSegment>)(object)flattenedFigure.GetPathFigure().Segments)[k], startOfSegment);
							bool flag2 = IsPointInsideGeometry(geoms[l], midOfSegment);
							if (flag2 && propertyID == 1)
							{
								flag = false;
								break;
							}
							if (!flag2 && propertyID == 2)
							{
								flag = false;
								break;
							}
						}
					}
					if (flag)
					{
						list.Add(new IndependentSegment(k, flattenedFigure.GetPathFigure()));
					}
				}
			}
		}
		return list;
	}

	private static Point GetMidOfSegment(PathSegment ps, Point segStart)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (ps is LineSegment)
		{
			Point endOfSegment = GetEndOfSegment(ps);
			return new Point((segStart.X + endOfSegment.X) / 2.0, (segStart.Y + endOfSegment.Y) / 2.0);
		}
		Point[] controlPoints = GetControlPoints(ps, segStart);
		return GetPointOnBezier(controlPoints, 0.5f);
	}

	private static List<PathFigure> CreateFigures(List<IndependentSegment> segments)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		List<PathFigure> list = new List<PathFigure>();
		while (segments.Count > 0)
		{
			PathFigure val = new PathFigure();
			list.Add(val);
			IndependentSegment independentSegment = segments[0];
			val.StartPoint = independentSegment.Start;
			bool flag;
			do
			{
				((PresentationFrameworkCollection<PathSegment>)(object)val.Segments).Add(CloneSegment(independentSegment.Segment, new Point(0.0, 0.0)));
				segments.Remove(independentSegment);
				if (segments.Count <= 0)
				{
					break;
				}
				flag = false;
				for (int i = 0; i < segments.Count; i++)
				{
					Point start = segments[i].Start;
					if (start.Equals(independentSegment.End))
					{
						independentSegment = segments[i];
						flag = true;
						break;
					}
					Point end = segments[i].End;
					if (end.Equals(independentSegment.End))
					{
						segments[i].FlipSegment();
						independentSegment = segments[i];
						flag = true;
						break;
					}
				}
			}
			while (flag);
		}
		JoinFigures(list);
		return list;
	}

	private static void SplitGeomsAtIntersections(List<FlattenedGeometry> geoms)
	{
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		List<Point>[][][] array = new List<Point>[geoms.Count][][];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new List<Point>[geoms[i].GetFlattenedFigures().Length][];
			for (int j = 0; j < array[i].Length; j++)
			{
				array[i][j] = new List<Point>[geoms[i].GetFlattenedFigures()[j].GetFlattenedSegments().Count];
				for (int k = 0; k < array[i][j].Length; k++)
				{
					array[i][j][k] = new List<Point>();
				}
			}
		}
		for (int l = 0; l < geoms.Count - 1; l++)
		{
			for (int m = l + 1; m < geoms.Count; m++)
			{
				FlattenedFigure[] flattenedFigures = geoms[l].GetFlattenedFigures();
				FlattenedFigure[] flattenedFigures2 = geoms[m].GetFlattenedFigures();
				for (int n = 0; n < flattenedFigures.Length; n++)
				{
					FlattenedFigure flattenedFigure = flattenedFigures[n];
					for (int num = 0; num < flattenedFigures2.Length; num++)
					{
						FlattenedFigure flattenedFigure2 = flattenedFigures2[num];
						for (int num2 = 0; num2 < flattenedFigure.GetFlattenedSegments().Count; num2++)
						{
							FlattenedSegment segment = flattenedFigure.GetFlattenedSegments()[num2];
							for (int num3 = 0; num3 < flattenedFigure2.GetFlattenedSegments().Count; num3++)
							{
								FlattenedSegment otherSegment = flattenedFigure2.GetFlattenedSegments()[num3];
								List<Point> intersections = GetIntersections(segment, otherSegment);
								for (int num4 = 0; num4 < intersections.Count; num4++)
								{
									array[l][n][num2].Add(intersections[num4]);
									array[m][num][num3].Add(intersections[num4]);
								}
							}
						}
					}
				}
			}
		}
		for (int num5 = 0; num5 < geoms.Count; num5++)
		{
			for (int num6 = 0; num6 < geoms[num5].GetFlattenedFigures().Length; num6++)
			{
				for (int num7 = 0; num7 < geoms[num5].GetFlattenedFigures()[num6].GetFlattenedSegments().Count; num7++)
				{
					SortIntersectionPointsAlongSegment(array[num5][num6][num7], geoms[num5].GetFlattenedFigures()[num6].GetFlattenedSegments()[num7]);
				}
			}
		}
		for (int num8 = 0; num8 < geoms.Count; num8++)
		{
			for (int num9 = 0; num9 < geoms[num8].GetFlattenedFigures().Length; num9++)
			{
				SplitSegmentsAtIntersections(array[num8][num9], geoms[num8].GetFlattenedFigures()[num9]);
			}
		}
	}

	private static Point[] GetControlPoints(PathSegment ps, Point start)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		if (ps is BezierSegment)
		{
			return new Point[4]
			{
				start,
				((BezierSegment)((ps is BezierSegment) ? ps : null)).Point1,
				((BezierSegment)((ps is BezierSegment) ? ps : null)).Point2,
				((BezierSegment)((ps is BezierSegment) ? ps : null)).Point3
			};
		}
		if (ps is QuadraticBezierSegment)
		{
			return new Point[3]
			{
				start,
				((QuadraticBezierSegment)((ps is QuadraticBezierSegment) ? ps : null)).Point1,
				((QuadraticBezierSegment)((ps is QuadraticBezierSegment) ? ps : null)).Point2
			};
		}
		throw new NotSupportedException("Unexpected segment type; must be a bezier");
	}

	private static void SortIntersectionPointsAlongSegment(List<Point> intersections, FlattenedSegment segment)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		Point val = segment.GetPoints()[0];
		double[] array = new double[intersections.Count];
		if (segment.GetPathSegment() is LineSegment)
		{
			for (int i = 0; i < intersections.Count; i++)
			{
				array[i] = Distance(val, intersections[i]);
			}
		}
		else
		{
			Point[] controlPoints = GetControlPoints(segment.GetPathSegment(), val);
			for (int j = 0; j < intersections.Count; j++)
			{
				array[j] = GetClosestTValueToPoint(controlPoints, intersections[j]);
			}
		}
		for (int k = 0; k < intersections.Count - 1; k++)
		{
			int num = k;
			for (int l = k; l < intersections.Count; l++)
			{
				if (array[l] < array[num])
				{
					num = l;
				}
			}
			Point value = intersections[k];
			intersections[k] = intersections[num];
			intersections[num] = value;
			double num2 = array[k];
			array[k] = array[num];
			array[num] = num2;
		}
	}

	private static List<Point> GetIntersections(FlattenedSegment segment, FlattenedSegment otherSegment)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		List<Point> list = new List<Point>();
		Point intersection = default;
		for (int i = 0; i < segment.GetPoints().Length - 1; i++)
		{
			for (int j = 0; j < otherSegment.GetPoints().Length - 1; j++)
			{
				if (Intersects(segment.GetPoints()[i], segment.GetPoints()[i + 1], otherSegment.GetPoints()[j], otherSegment.GetPoints()[j + 1], ref intersection))
				{
					list.Add(new Point(intersection.X, intersection.Y));
				}
			}
		}
		return list;
	}

	private static Rect GetBoundsOfPoints(Point[] pointBuf, int startIndex, int endIndex)
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		double num = double.MaxValue;
		double num2 = double.MaxValue;
		double num3 = double.MinValue;
		double num4 = double.MinValue;
		for (int i = startIndex; i <= endIndex; i++)
		{
			if (pointBuf[i].X < num)
			{
				num = pointBuf[i].X;
			}
			if (pointBuf[i].Y < num2)
			{
				num2 = pointBuf[i].Y;
			}
			if (pointBuf[i].X > num3)
			{
				num3 = pointBuf[i].X;
			}
			if (pointBuf[i].Y > num4)
			{
				num4 = pointBuf[i].Y;
			}
		}
		return new Rect(num, num2, num3 - num, num4 - num2);
	}

	private static void SplitSegmentsAtIntersections(List<Point>[] figureIntersections, FlattenedFigure pf)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		PathSegmentCollection val = new PathSegmentCollection();
		for (int i = 0; i < figureIntersections.Length; i++)
		{
			List<Point> list = figureIntersections[i];
			PathSegment val2 = CloneSegment(pf.GetFlattenedSegments()[i].GetPathSegment(), new Point(0.0, 0.0));
			if (val2 == null)
			{
				throw new ArgumentException("Unknown segment type");
			}
			((PresentationFrameworkCollection<PathSegment>)(object)val).Add(val2);
			Point segmentStart = GetStartOfSegment(pf.GetPathFigure(), i);
			for (int j = 0; j < list.Count; j++)
			{
				PathSegment[] array = Split(((PresentationFrameworkCollection<PathSegment>)(object)val)[((PresentationFrameworkCollection<PathSegment>)(object)val).Count - 1], segmentStart, list[j]);
				((PresentationFrameworkCollection<PathSegment>)(object)val)[((PresentationFrameworkCollection<PathSegment>)(object)val).Count - 1] = array[0];
				((PresentationFrameworkCollection<PathSegment>)(object)val).Add(array[1]);
				segmentStart = list[j];
			}
		}
		pf.GetPathFigure().Segments = val;
	}

	public static double GetClosestTValueToPoint(Point[] bezierControls, Point p)
	{
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		Point[] array = new Point[bezierControls.Length];
		Array.Copy(bezierControls, array, bezierControls.Length);
		bezierControls = array;
		double num = -1.0;
		double num2 = double.MaxValue;
		List<double> list = new List<double>();
		List<Point[]> list2 = new List<Point[]>();
		list.Add(0.5);
		list2.Add(bezierControls);
		List<double> list3 = new List<double>();
		List<Point[]> list4 = new List<Point[]>();
		double num3 = 0.25;
		double distance = 1.0;
		while (true)
		{
			for (int i = 0; i < list2.Count; i++)
			{
				Point[] array2 = list2[i];
				if (AreAllPointsWithinManhattanDistanceOfEachOther(array2, distance))
				{
					Point pointOnBezier = GetPointOnBezier(list2[i], (float)list[i]);
					if (Distance(p, pointOnBezier) < num2)
					{
						num2 = Distance(p, pointOnBezier);
						num = list[i];
					}
					continue;
				}
				Point[] array3 = SplitBezierAtTValue(array2, 0.5f);
				Rect boundsOfPoints = GetBoundsOfPoints(array3, 0, array2.Length - 1);
				Rect boundsOfPoints2 = GetBoundsOfPoints(array3, array2.Length, array3.Length - 1);
				if ((p.X >= boundsOfPoints.Left && p.X <= boundsOfPoints.Right) || (p.Y >= boundsOfPoints.Top && p.Y <= boundsOfPoints.Bottom))
				{
					Point[] array4 = new Point[array2.Length];
					Array.Copy(array3, 0, array4, 0, array4.Length);
					list4.Add(array4);
					list3.Add(list[i] - num3);
				}
				if ((p.X >= boundsOfPoints2.Left && p.X <= boundsOfPoints2.Right) || (p.Y >= boundsOfPoints2.Top && p.Y <= boundsOfPoints2.Bottom))
				{
					Point[] array4 = new Point[array2.Length];
					Array.Copy(array3, array4.Length, array4, 0, array4.Length);
					list4.Add(array4);
					list3.Add(list[i] + num3);
				}
			}
			if (list4.Count <= 0)
			{
				break;
			}
			List<double> list5 = list;
			list = list3;
			list3 = list5;
			list3.Clear();
			List<Point[]> list6 = list2;
			list2 = list4;
			list4 = list6;
			list4.Clear();
			num3 /= 2.0;
		}
		if (num != -1.0)
		{
			return num;
		}
		return list[0];
	}

	private static bool AreAllPointsWithinManhattanDistanceOfEachOther(Point[] points, double distance)
	{
		for (int i = 0; i < points.Length - 1; i++)
		{
			for (int j = i + 1; j < points.Length; j++)
			{
				double num = Math.Abs(points[i].X - points[j].X);
				double num2 = Math.Abs(points[i].Y - points[j].Y);
				if (num + num2 > distance)
				{
					return false;
				}
			}
		}
		return true;
	}

	public static Point[] SplitBezierAtTValue(Point[] bezierControls, float val)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		Point[] array = new Point[bezierControls.Length];
		Array.Copy(bezierControls, array, bezierControls.Length);
		bezierControls = array;
		int num = bezierControls.Length;
		Point[] array2 = new Point[num * 2];
		for (int i = 0; i < bezierControls.Length; i++)
		{
			ref Point reference = ref array2[i];
			reference = bezierControls[0];
			ref Point reference2 = ref array2[array2.Length - 1 - i];
			reference2 = bezierControls[num - 1];
			num--;
			for (int j = 0; j < num; j++)
			{
				ref Point reference3 = ref bezierControls[j];
				reference3 = GetPointOnLine(bezierControls[j], bezierControls[j + 1], val);
			}
		}
		return array2;
	}

	public static PathSegment[] Split(PathSegment ps, Point segmentStart, Point splitLocation)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected Obj, but got Unknown
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Expected Obj, but got Unknown
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Expected Obj, but got Unknown
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		ps = CloneSegment(ps, new Point(0.0, 0.0));
		PathSegment[] array = new PathSegment[2];
		if (ps is LineSegment)
		{
			LineSegment val = new LineSegment();
			val.Point = splitLocation;
			LineSegment val2 = new LineSegment();
			val2.Point = GetEndOfSegment(ps);
			array[0] = (PathSegment)(object)val;
			array[1] = (PathSegment)(object)val2;
		}
		else if (ps is QuadraticBezierSegment)
		{
			QuadraticBezierSegment val3 = (QuadraticBezierSegment)(object)((ps is QuadraticBezierSegment) ? ps : null);
			Point[] bezierControls = new Point[3] { segmentStart, val3.Point1, val3.Point2 };
			float val4 = (float)GetClosestTValueToPoint(bezierControls, splitLocation);
			Point[] array2 = SplitBezierAtTValue(bezierControls, val4);
			QuadraticBezierSegment val5 = new QuadraticBezierSegment();
			val5.Point1 = array2[1];
			val5.Point2 = splitLocation;
			QuadraticBezierSegment val6 = new QuadraticBezierSegment();
			val6.Point1 = array2[4];
			val6.Point2 = val3.Point2;
			array[0] = (PathSegment)(object)val5;
			array[1] = (PathSegment)(object)val6;
		}
		else
		{
			if (!(ps is BezierSegment))
			{
				if (ps is ArcSegment)
				{
					throw new NotSupportedException("Arc segments should never make it this far");
				}
				if (ps is PolyLineSegment)
				{
					throw new NotSupportedException("Polyline segments should never make it this far");
				}
				if (ps is PolyBezierSegment)
				{
					throw new NotSupportedException("Polyline segments should never make it this far");
				}
				throw new ArgumentException("Unknown segment type");
			}
			BezierSegment val7 = (BezierSegment)(object)((ps is BezierSegment) ? ps : null);
			Point[] bezierControls2 = new Point[4] { segmentStart, val7.Point1, val7.Point2, val7.Point3 };
			float val8 = (float)GetClosestTValueToPoint(bezierControls2, splitLocation);
			Point[] array3 = SplitBezierAtTValue(bezierControls2, val8);
			BezierSegment val9 = new BezierSegment();
			val9.Point1 = array3[1];
			val9.Point2 = array3[2];
			val9.Point3 = splitLocation;
			BezierSegment val10 = new BezierSegment();
			val10.Point1 = array3[5];
			val10.Point2 = array3[6];
			val10.Point3 = val7.Point3;
			array[0] = (PathSegment)(object)val9;
			array[1] = (PathSegment)(object)val10;
		}
		return array;
	}

	public static Point[] FlattenBezier(BezierSegment bezier, Point start, double aproxSegmentLength)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		Point[] points = new Point[4] { start, bezier.Point1, bezier.Point2, bezier.Point3 };
		return FlattenBezier(points, aproxSegmentLength);
	}

	public static Point[] FlattenBezier(QuadraticBezierSegment bezier, Point start, double aproxSegmentLength)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		Point[] points = new Point[3] { start, bezier.Point1, bezier.Point2 };
		return FlattenBezier(points, aproxSegmentLength);
	}

	public static Point[] FlattenBezier(Point[] points, double aproxSegmentLength)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.0;
		for (int i = 0; i < points.Length - 1; i++)
		{
			num += Distance(points[i], points[i + 1]);
		}
		int num2 = (int)(num / aproxSegmentLength) + 1;
		Point[] array = new Point[num2 + 1];
		for (int j = 0; j < array.Length; j++)
		{
			Point pointOnBezier = GetPointOnBezier(points, (float)j / (float)num2);
			array[j] = pointOnBezier;
		}
		List<Point> list = new List<Point>(num2 + 1);
		list.Add(array[0]);
		list.Add(array[1]);
		Point val = CartesianToPolar(array[1], array[0]);
		double num3 = val.X;
		int num4 = 1;
		for (int k = 2; k < array.Length; k++)
		{
			Point val2 = CartesianToPolar(array[k], array[num4]);
			double x = val2.X;
			if (Math.Abs(x - num3) > 0.05)
			{
				num3 = x;
				num4 = k;
				list.Add(array[k]);
			}
		}
		Point val3 = list.Last();
		if (!val3.Equals(array.Last()))
		{
			list.Add(array.Last());
		}
		array = new Point[list.Count];
		for (int l = 0; l < list.Count; l++)
		{
			ref Point reference = ref array[l];
			reference = list[l];
		}
		return array;
	}

	public static Point GetPointOnBezier(Point[] points, float t)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		while (points.Length > 1)
		{
			Point[] array = new Point[points.Length - 1];
			for (int i = 0; i < points.Length - 1; i++)
			{
				ref Point reference = ref array[i];
				reference = GetPointOnLine(points[i], points[i + 1], t);
			}
			points = array;
		}
		return points[0];
	}

	public static Point GetPointOnLine(Point p1, Point p2, float t)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		double num = p2.X - p1.X;
		double num2 = p2.Y - p1.Y;
		return new Point(p1.X + num * (double)t, p1.Y + num2 * (double)t);
	}

	private static void FlipAllSegmentsOfFigure(PathFigure pf)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected Obj, but got Unknown
		Point segStart = pf.StartPoint;
		pf.StartPoint = GetEndOfSegment(((IEnumerable<PathSegment>)pf.Segments).Last());
		foreach (PathSegment item in (PresentationFrameworkCollection<PathSegment>)(object)pf.Segments)
		{
			Point endOfSegment = GetEndOfSegment(item);
			FlipSegment(item, segStart, endOfSegment);
			segStart = endOfSegment;
		}
		PathSegmentCollection val = new PathSegmentCollection();
		while (((PresentationFrameworkCollection<PathSegment>)(object)pf.Segments).Count > 0)
		{
			PathSegment val2 = ((IEnumerable<PathSegment>)pf.Segments).Last();
			((PresentationFrameworkCollection<PathSegment>)(object)pf.Segments).RemoveAt(((PresentationFrameworkCollection<PathSegment>)(object)pf.Segments).Count - 1);
			((PresentationFrameworkCollection<PathSegment>)(object)val).Add(val2);
		}
		pf.Segments = val;
	}

	private static void FlipSegment(PathSegment segment, Point segStart, Point segEnd)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Invalid comparison between Unknown and I4
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		SetEndOfSegment(segment, segStart);
		if (segment is QuadraticBezierSegment)
		{
			return;
		}
		if (segment is BezierSegment)
		{
			Point point = ((BezierSegment)((segment is BezierSegment) ? segment : null)).Point1;
			((BezierSegment)((segment is BezierSegment) ? segment : null)).Point1 = ((BezierSegment)((segment is BezierSegment) ? segment : null)).Point2;
			((BezierSegment)((segment is BezierSegment) ? segment : null)).Point2 = point;
		}
		else
		{
			if (segment is LineSegment)
			{
				return;
			}
			if (segment is ArcSegment)
			{
				((ArcSegment)((segment is ArcSegment) ? segment : null)).Point = segStart;
				if ((int)((ArcSegment)((segment is ArcSegment) ? segment : null)).SweepDirection == 1)
				{
					((ArcSegment)((segment is ArcSegment) ? segment : null)).SweepDirection = (SweepDirection)0;
				}
				else
				{
					((ArcSegment)((segment is ArcSegment) ? segment : null)).SweepDirection = (SweepDirection)1;
				}
				return;
			}
			if (segment is PolyLineSegment)
			{
				throw new NotSupportedException("PolyLine segments should never make it this far");
			}
			if (!(segment is PolyBezierSegment))
			{
				throw new ArgumentException("Unknown segment type");
			}
			PolyBezierSegment val = (PolyBezierSegment)(object)((segment is PolyBezierSegment) ? segment : null);
			for (int i = 0; i < (((PresentationFrameworkCollection<Point>)(object)val.Points).Count - 1) / 2; i++)
			{
				Point point = ((PresentationFrameworkCollection<Point>)(object)val.Points)[i];
				((PresentationFrameworkCollection<Point>)(object)val.Points)[i] = ((PresentationFrameworkCollection<Point>)(object)val.Points)[((PresentationFrameworkCollection<Point>)(object)val.Points).Count - 2 - i];
				((PresentationFrameworkCollection<Point>)(object)val.Points)[((PresentationFrameworkCollection<Point>)(object)val.Points).Count - 2 - i] = point;
			}
		}
	}

	public static PathFigure ConvertEllipseToBeziers(double ellipseWidth, double ellipseHeight)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected Obj, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected Obj, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Expected Obj, but got Unknown
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Expected Obj, but got Unknown
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		PathFigure val = new PathFigure();
		val.StartPoint = new Point(0.0, ellipseHeight / 2.0);
		BezierSegment val2 = new BezierSegment();
		val2.Point1 = new Point(0.0, 0.225 * ellipseHeight);
		val2.Point2 = new Point(0.225 * ellipseWidth, 0.0);
		val2.Point3 = new Point(ellipseWidth / 2.0, 0.0);
		((PresentationFrameworkCollection<PathSegment>)(object)val.Segments).Add((PathSegment)(object)val2);
		BezierSegment val3 = new BezierSegment();
		val3.Point1 = new Point(ellipseWidth - 0.225 * ellipseWidth, 0.0);
		val3.Point2 = new Point(ellipseWidth, 0.225 * ellipseHeight);
		val3.Point3 = new Point(ellipseWidth, ellipseHeight / 2.0);
		((PresentationFrameworkCollection<PathSegment>)(object)val.Segments).Add((PathSegment)(object)val3);
		BezierSegment val4 = new BezierSegment();
		val4.Point1 = new Point(ellipseWidth, ellipseHeight - 0.225 * ellipseHeight);
		val4.Point2 = new Point(ellipseWidth - 0.225 * ellipseWidth, ellipseHeight);
		val4.Point3 = new Point(ellipseWidth / 2.0, ellipseHeight);
		((PresentationFrameworkCollection<PathSegment>)(object)val.Segments).Add((PathSegment)(object)val4);
		BezierSegment val5 = new BezierSegment();
		val5.Point1 = new Point(0.225 * ellipseWidth, ellipseHeight);
		val5.Point2 = new Point(0.0, ellipseHeight - 0.225 * ellipseHeight);
		val5.Point3 = new Point(0.0, ellipseHeight / 2.0);
		((PresentationFrameworkCollection<PathSegment>)(object)val.Segments).Add((PathSegment)(object)val5);
		return val;
	}

	public static PathFigure ConvertArcSegmentToBeziers(ArcSegment arc, Point arcStart)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected Obj, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected Obj, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected Obj, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Expected Obj, but got Unknown
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		Size size = arc.Size;
		double ellipseWidth = size.Width * 2.0;
		Size size2 = arc.Size;
		PathFigure figure = ConvertEllipseToBeziers(ellipseWidth, size2.Height * 2.0);
		PathGeometry val = new PathGeometry();
		((PresentationFrameworkCollection<PathFigure>)(object)val.Figures).Add(new PathFigure());
		((PresentationFrameworkCollection<PathFigure>)(object)val.Figures)[0].StartPoint = arcStart;
		ArcSegment val2 = (ArcSegment)CloneSegment((PathSegment)(object)arc, new Point(0.0, 0.0));
		ArcSegment val3 = (ArcSegment)CloneSegment((PathSegment)(object)arc, new Point(0.0, 0.0));
		val3.Point = arcStart;
		val3.IsLargeArc = !val2.IsLargeArc;
		((PresentationFrameworkCollection<PathSegment>)(object)((PresentationFrameworkCollection<PathFigure>)(object)val.Figures)[0].Segments).Add((PathSegment)(object)val2);
		((PresentationFrameworkCollection<PathSegment>)(object)((PresentationFrameworkCollection<PathFigure>)(object)val.Figures)[0].Segments).Add((PathSegment)(object)val3);
		Rect bounds = ((Geometry)val).Bounds;
		double left = bounds.Left;
		Rect bounds2 = ((Geometry)val).Bounds;
		Point offset = new Point(left, bounds2.Top);
		figure = CloneFigure(figure, offset);
		Point endOfSegment = GetEndOfSegment((PathSegment)(object)arc);
		Rect val4;
		for (int i = 0; i < ((PresentationFrameworkCollection<PathSegment>)(object)figure.Segments).Count; i++)
		{
			Point startOfSegment = GetStartOfSegment(figure, i);
			Point endOfSegment2 = GetEndOfSegment(((PresentationFrameworkCollection<PathSegment>)(object)figure.Segments)[i]);
			val4 = new Rect(startOfSegment, endOfSegment2);
			if (IsPointWithinManhattanDistance(arcStart, startOfSegment, 1.0) || IsPointWithinManhattanDistance(arcStart, endOfSegment2, 1.0))
			{
				break;
			}
			if (val4.Contains(arcStart))
			{
				PathSegment[] array = Split(((PresentationFrameworkCollection<PathSegment>)(object)figure.Segments)[i], startOfSegment, arcStart);
				((PresentationFrameworkCollection<PathSegment>)(object)figure.Segments)[i] = array[1];
				((PresentationFrameworkCollection<PathSegment>)(object)figure.Segments).Insert(i, array[0]);
				break;
			}
		}
		for (int j = 0; j < ((PresentationFrameworkCollection<PathSegment>)(object)figure.Segments).Count; j++)
		{
			Point startOfSegment = GetStartOfSegment(figure, j);
			Point endOfSegment2 = GetEndOfSegment(((PresentationFrameworkCollection<PathSegment>)(object)figure.Segments)[j]);
			val4 = new Rect(startOfSegment, endOfSegment2);
			if (IsPointWithinManhattanDistance(endOfSegment, startOfSegment, 1.0) || IsPointWithinManhattanDistance(endOfSegment, endOfSegment2, 1.0))
			{
				break;
			}
			if (val4.Contains(endOfSegment))
			{
				PathSegment[] array = Split(((PresentationFrameworkCollection<PathSegment>)(object)figure.Segments)[j], startOfSegment, endOfSegment);
				((PresentationFrameworkCollection<PathSegment>)(object)figure.Segments)[j] = array[1];
				((PresentationFrameworkCollection<PathSegment>)(object)figure.Segments).Insert(j, array[0]);
				break;
			}
		}
		List<IndependentSegment> list = new List<IndependentSegment>();
		for (int k = 0; k < ((PresentationFrameworkCollection<PathSegment>)(object)figure.Segments).Count; k++)
		{
			list.Add(new IndependentSegment(k, figure));
		}
		int num = 0;
		int num2 = 0;
		for (int l = 0; l < list.Count; l++)
		{
			if (IsPointWithinManhattanDistance(list[l].End, endOfSegment, 1.0))
			{
				num2 = l;
			}
			if (IsPointWithinManhattanDistance(list[l].Start, arcStart, 1.0))
			{
				num = l;
			}
		}
		PathFigure val5 = new PathFigure();
		val5.StartPoint = arcStart;
		int count = list.Count;
		int num3 = 1;
		if (((object)arc.SweepDirection).Equals((object)(SweepDirection)0))
		{
			num3 = -1;
			num--;
			num %= count;
			num2++;
			num2 %= count;
			foreach (IndependentSegment item in list)
			{
				item.FlipSegment();
			}
		}
		int num4 = num;
		while (true)
		{
			((PresentationFrameworkCollection<PathSegment>)(object)val5.Segments).Add(CloneSegment(list[num4].Segment, new Point(0.0, 0.0)));
			if (num4 == num2)
			{
				break;
			}
			num4 += num3;
			if (num4 >= count)
			{
				num4 = 0;
			}
			else if (num4 < 0)
			{
				num4 = count - 1;
			}
		}
		return val5;
	}

	public static bool IsPointWithinManhattanDistance(Point p1, Point p2, double distance)
	{
		return Math.Abs(p1.X - p2.X) + Math.Abs(p1.Y - p2.Y) < distance;
	}

	public static PathFigure ConvertRectangleToFigure(Rectangle rect)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected Obj, but got Unknown
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected Obj, but got Unknown
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Expected Obj, but got Unknown
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Expected Obj, but got Unknown
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Expected Obj, but got Unknown
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Expected Obj, but got Unknown
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Expected Obj, but got Unknown
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		double width = ((FrameworkElement)rect).Width;
		double height = ((FrameworkElement)rect).Height;
		double radiusX = rect.RadiusX;
		double radiusY = rect.RadiusY;
		PathFigure val = new PathFigure();
		val.StartPoint = new Point(radiusX, 0.0);
		LineSegment val2 = new LineSegment();
		val2.Point = new Point(width - radiusX, 0.0);
		((PresentationFrameworkCollection<PathSegment>)(object)val.Segments).Add((PathSegment)(object)val2);
		BezierSegment val3 = new BezierSegment();
		val3.Point1 = new Point(width - 0.45 * radiusX, 0.0);
		val3.Point2 = new Point(width, 0.45 * radiusY);
		val3.Point3 = new Point(width, radiusY);
		((PresentationFrameworkCollection<PathSegment>)(object)val.Segments).Add((PathSegment)(object)val3);
		LineSegment val4 = new LineSegment();
		val4.Point = new Point(width, height - radiusY);
		((PresentationFrameworkCollection<PathSegment>)(object)val.Segments).Add((PathSegment)(object)val4);
		BezierSegment val5 = new BezierSegment();
		val5.Point1 = new Point(width, height - 0.45 * radiusY);
		val5.Point2 = new Point(width - 0.45 * radiusX, height);
		val5.Point3 = new Point(width - radiusX, height);
		((PresentationFrameworkCollection<PathSegment>)(object)val.Segments).Add((PathSegment)(object)val5);
		LineSegment val6 = new LineSegment();
		val6.Point = new Point(radiusX, height);
		((PresentationFrameworkCollection<PathSegment>)(object)val.Segments).Add((PathSegment)(object)val6);
		BezierSegment val7 = new BezierSegment();
		val7.Point1 = new Point(0.45 * radiusX, height);
		val7.Point2 = new Point(0.0, height - 0.45 * radiusY);
		val7.Point3 = new Point(0.0, height - radiusY);
		((PresentationFrameworkCollection<PathSegment>)(object)val.Segments).Add((PathSegment)(object)val7);
		LineSegment val8 = new LineSegment();
		val8.Point = new Point(0.0, radiusY);
		((PresentationFrameworkCollection<PathSegment>)(object)val.Segments).Add((PathSegment)(object)val8);
		BezierSegment val9 = new BezierSegment();
		val9.Point1 = new Point(0.0, 0.45 * radiusY);
		val9.Point2 = new Point(0.45 * radiusX, 0.0);
		val9.Point3 = new Point(radiusX, 0.0);
		((PresentationFrameworkCollection<PathSegment>)(object)val.Segments).Add((PathSegment)(object)val9);
		return val;
	}
}
