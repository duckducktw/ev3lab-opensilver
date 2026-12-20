using System.Windows;
using System.Windows.Media;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

internal class PointLineChecker : BasePathVisitor
{
	private int _pointCount;

	private int _lineCount;

	public bool CheckPoints(PathGeometry pg, int expectedPoints, int expectedLines)
	{
		_pointCount = (_lineCount = 0);
		BasePathVisitorTraverser basePathVisitorTraverser = new BasePathVisitorTraverser(this);
		basePathVisitorTraverser.Accept(pg);
		if (_pointCount == expectedPoints)
		{
			return _lineCount != expectedLines;
		}
		return true;
	}

	public override void Visit(PathFigure figure)
	{
		_pointCount++;
	}

	public override void Visit(PolyLineSegment segment)
	{
		_pointCount += ((PresentationFrameworkCollection<Point>)(object)segment.Points).Count;
	}

	public override void Visit(LineSegment segment)
	{
		_pointCount++;
	}

	public override void Visit(QuadraticBezierSegment segment)
	{
		_pointCount += 2;
		_lineCount += 2;
	}

	public override void Visit(BezierSegment segment)
	{
		_pointCount += 3;
		_lineCount += 2;
	}

	public override void Visit(ArcSegment segment)
	{
		_pointCount++;
	}
}
