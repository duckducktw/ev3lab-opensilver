using System.Windows;
using System.Windows.Media;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal class FigureCreator
{
	internal static readonly Rect DefaultBoundingBox = new Rect(0.0, 0.0, 10.0, 10.0);

	private readonly bool _isFilled;

	private readonly string _name;

	private readonly ShapeType _shapeType;

	internal string Name => _name;

	internal ShapeType ShapeType => _shapeType;

	internal FigureCreator(ShapeType shapeType, bool isFilled)
	{
		_isFilled = isFilled;
		_shapeType = shapeType;
		string text = shapeType.ToString();
		_name = (isFilled ? text : (text + "Outline"));
	}

	internal PathFigure CreateFigure(Rect boundingBox)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		PathFigure val = _shapeType switch
		{
			ShapeType.Diamond => CreateDiamond(boundingBox), 
			ShapeType.Ellipse => CreateEllipse(boundingBox), 
			ShapeType.InwardTriangle => CreateInwardTriangle(boundingBox), 
			ShapeType.OutwardTriangle => CreateOutwardTriangle(boundingBox), 
			ShapeType.Rectangle => CreateRectangle(boundingBox), 
			_ => throw ExceptionBuilderBase.NotSupported(), 
		};
		val.IsFilled = _isFilled;
		return val;
	}

	internal bool VerifyFigure(PathFigure figure, Rect boundingBox)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (figure.IsFilled != _isFilled)
		{
			return false;
		}
		return _shapeType switch
		{
			ShapeType.Diamond => VerifyDiamond(figure, boundingBox), 
			ShapeType.Ellipse => VerifyEllipse(figure, boundingBox), 
			ShapeType.InwardTriangle => VerifyInwardTriangle(figure, boundingBox), 
			ShapeType.OutwardTriangle => VerifyOutwardTriangle(figure, boundingBox), 
			ShapeType.Rectangle => VerifyRectangle(figure, boundingBox), 
			_ => throw ExceptionBuilderBase.NotSupported(), 
		};
	}

	private static PathFigure CreateRectangle(Rect boundingBox)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected Obj, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected Obj, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		PathFigure val = new PathFigure();
		val.StartPoint = new Point(boundingBox.Left, boundingBox.Top);
		PathSegmentCollection segments = val.Segments;
		LineSegment val2 = new LineSegment();
		val2.Point = new Point(boundingBox.Right, boundingBox.Top);
		((PresentationFrameworkCollection<PathSegment>)(object)segments).Add((PathSegment)(object)val2);
		PathSegmentCollection segments2 = val.Segments;
		LineSegment val3 = new LineSegment();
		val3.Point = new Point(boundingBox.Right, boundingBox.Bottom);
		((PresentationFrameworkCollection<PathSegment>)(object)segments2).Add((PathSegment)(object)val3);
		PathSegmentCollection segments3 = val.Segments;
		LineSegment val4 = new LineSegment();
		val4.Point = new Point(boundingBox.Left, boundingBox.Bottom);
		((PresentationFrameworkCollection<PathSegment>)(object)segments3).Add((PathSegment)(object)val4);
		val.IsClosed = true;
		return val;
	}

	private static bool VerifyRectangle(PathFigure figure, Rect boundingBox)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (figure.StartPoint == TopLeft(boundingBox))
		{
			return ((PresentationFrameworkCollection<PathSegment>)(object)figure.Segments)[1].AssertType<LineSegment>(new string[0]).Point == BottomRight(boundingBox);
		}
		return false;
	}

	private static PathFigure CreateDiamond(Rect boundingBox)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected Obj, but got Unknown
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		PathFigure val = new PathFigure();
		double num = boundingBox.X + 0.5 * boundingBox.Width;
		double num2 = boundingBox.Y + 0.5 * boundingBox.Height;
		val.StartPoint = new Point(num, boundingBox.Top);
		PathSegmentCollection segments = val.Segments;
		LineSegment val2 = new LineSegment();
		val2.Point = new Point(boundingBox.Right, num2);
		((PresentationFrameworkCollection<PathSegment>)(object)segments).Add((PathSegment)(object)val2);
		PathSegmentCollection segments2 = val.Segments;
		LineSegment val3 = new LineSegment();
		val3.Point = new Point(num, boundingBox.Bottom);
		((PresentationFrameworkCollection<PathSegment>)(object)segments2).Add((PathSegment)(object)val3);
		PathSegmentCollection segments3 = val.Segments;
		LineSegment val4 = new LineSegment();
		val4.Point = new Point(boundingBox.Left, num2);
		((PresentationFrameworkCollection<PathSegment>)(object)segments3).Add((PathSegment)(object)val4);
		val.IsClosed = true;
		return val;
	}

	private static bool VerifyDiamond(PathFigure figure, Rect boundingBox)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		Point startPoint = figure.StartPoint;
		if (startPoint.Y == boundingBox.Top)
		{
			Point point = ((LineSegment)((PresentationFrameworkCollection<PathSegment>)(object)figure.Segments)[0]).Point;
			if (point.X == boundingBox.Right)
			{
				Point point2 = ((LineSegment)((PresentationFrameworkCollection<PathSegment>)(object)figure.Segments)[1]).Point;
				if (point2.Y == boundingBox.Bottom)
				{
					Point point3 = ((LineSegment)((PresentationFrameworkCollection<PathSegment>)(object)figure.Segments)[2]).Point;
					return point3.X == boundingBox.Left;
				}
			}
		}
		return false;
	}

	private static PathFigure CreateEllipse(Rect boundingBox)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected Obj, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected Obj, but got Unknown
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		Size size = new Size(boundingBox.Width / 2.0, boundingBox.Height / 2.0);
		double num = boundingBox.Y + 0.5 * boundingBox.Height;
		Point val = new Point(boundingBox.Left, num);
		PathFigure val2 = new PathFigure();
		val2.StartPoint = val;
		PathSegmentCollection segments = val2.Segments;
		ArcSegment val3 = new ArcSegment();
		val3.Size = size;
		val3.Point = new Point(boundingBox.Right, num);
		((PresentationFrameworkCollection<PathSegment>)(object)segments).Add((PathSegment)(object)val3);
		PathSegmentCollection segments2 = val2.Segments;
		ArcSegment val4 = new ArcSegment();
		val4.Size = size;
		val4.Point = val;
		((PresentationFrameworkCollection<PathSegment>)(object)segments2).Add((PathSegment)(object)val4);
		val2.IsClosed = true;
		return val2;
	}

	private static bool VerifyEllipse(PathFigure figure, Rect boundingBox)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		double num = boundingBox.Y + 0.5 * boundingBox.Height;
		Point val = new Point(boundingBox.Left, num);
		Size val2 = new Size(boundingBox.Width / 2.0, boundingBox.Height / 2.0);
		ArcSegment val3 = ((PresentationFrameworkCollection<PathSegment>)(object)figure.Segments)[0].AssertType<ArcSegment>(new string[0]);
		ArcSegment val4 = ((PresentationFrameworkCollection<PathSegment>)(object)figure.Segments)[1].AssertType<ArcSegment>(new string[0]);
		if (figure.StartPoint == val && val3.Point == new Point(boundingBox.Right, num) && val3.Size == val2 && val4.Point == val)
		{
			return val4.Size == val2;
		}
		return false;
	}

	private static PathFigure CreateInwardTriangle(Rect boundingBox)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		PathFigure val = new PathFigure();
		double num = boundingBox.X + 0.5 * boundingBox.Width;
		val.StartPoint = new Point(num, boundingBox.Top);
		PathSegmentCollection segments = val.Segments;
		LineSegment val2 = new LineSegment();
		val2.Point = new Point(boundingBox.Right, boundingBox.Bottom);
		((PresentationFrameworkCollection<PathSegment>)(object)segments).Add((PathSegment)(object)val2);
		PathSegmentCollection segments2 = val.Segments;
		LineSegment val3 = new LineSegment();
		val3.Point = new Point(boundingBox.Left, boundingBox.Bottom);
		((PresentationFrameworkCollection<PathSegment>)(object)segments2).Add((PathSegment)(object)val3);
		val.IsClosed = true;
		return val;
	}

	private static bool VerifyInwardTriangle(PathFigure figure, Rect boundingBox)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		Point point = ((PresentationFrameworkCollection<PathSegment>)(object)figure.Segments)[0].AssertType<LineSegment>(new string[0]).Point;
		Point point2 = ((PresentationFrameworkCollection<PathSegment>)(object)figure.Segments)[1].AssertType<LineSegment>(new string[0]).Point;
		Point startPoint = figure.StartPoint;
		if (startPoint.Y == boundingBox.Top && point2.X == boundingBox.Left)
		{
			return point == BottomRight(boundingBox);
		}
		return false;
	}

	private static PathFigure CreateOutwardTriangle(Rect boundingBox)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		PathFigure val = new PathFigure();
		double num = boundingBox.X + 0.5 * boundingBox.Width;
		val.StartPoint = new Point(boundingBox.Left, boundingBox.Top);
		PathSegmentCollection segments = val.Segments;
		LineSegment val2 = new LineSegment();
		val2.Point = new Point(boundingBox.Right, boundingBox.Top);
		((PresentationFrameworkCollection<PathSegment>)(object)segments).Add((PathSegment)(object)val2);
		PathSegmentCollection segments2 = val.Segments;
		LineSegment val3 = new LineSegment();
		val3.Point = new Point(num, boundingBox.Bottom);
		((PresentationFrameworkCollection<PathSegment>)(object)segments2).Add((PathSegment)(object)val3);
		val.IsClosed = true;
		return val;
	}

	private static bool VerifyOutwardTriangle(PathFigure figure, Rect boundingBox)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (figure.StartPoint == TopLeft(boundingBox))
		{
			Point point = ((PresentationFrameworkCollection<PathSegment>)(object)figure.Segments)[0].AssertType<LineSegment>(new string[0]).Point;
			if (point.X == boundingBox.Right)
			{
				Point point2 = ((PresentationFrameworkCollection<PathSegment>)(object)figure.Segments)[1].AssertType<LineSegment>(new string[0]).Point;
				return point2.Y == boundingBox.Bottom;
			}
		}
		return false;
	}

	private static Point TopLeft(Rect boundingBox)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		return new Point(boundingBox.Left, boundingBox.Top);
	}

	private static Point BottomRight(Rect boundingBox)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		return new Point(boundingBox.Right, boundingBox.Bottom);
	}

	static FigureCreator()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
	}
}
