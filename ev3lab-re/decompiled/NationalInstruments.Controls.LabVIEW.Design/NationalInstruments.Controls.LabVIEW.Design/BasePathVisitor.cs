using System.Windows.Media;
using System.Windows.Shapes;

namespace NationalInstruments.Controls.LabVIEW.Design;

public abstract class BasePathVisitor : IPathVisitor
{
	public virtual void Visit(Path p)
	{
	}

	public virtual void Visit(PathGeometry geometry)
	{
	}

	public virtual void Visit(Geometry geometry)
	{
	}

	public virtual void Visit(PathFigure figure)
	{
	}

	public virtual void Visit(PolyLineSegment segment)
	{
	}

	public virtual void Visit(LineSegment segment)
	{
	}

	public virtual void Visit(QuadraticBezierSegment segment)
	{
	}

	public virtual void Visit(BezierSegment segment)
	{
	}

	public virtual void Visit(ArcSegment segment)
	{
	}
}
