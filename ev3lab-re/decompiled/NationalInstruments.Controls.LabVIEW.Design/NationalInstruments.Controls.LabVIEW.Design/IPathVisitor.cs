using System.Windows.Media;
using System.Windows.Shapes;

namespace NationalInstruments.Controls.LabVIEW.Design;

public interface IPathVisitor
{
	void Visit(Path p);

	void Visit(PathGeometry geometry);

	void Visit(Geometry geometry);

	void Visit(PathFigure figure);

	void Visit(PolyLineSegment segment);

	void Visit(LineSegment segment);

	void Visit(QuadraticBezierSegment segment);

	void Visit(BezierSegment segment);

	void Visit(ArcSegment segment);
}
