using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;

namespace NationalInstruments.Controls.LabVIEW.Design;

public class BasePathVisitorTraverser
{
	private IPathVisitor _visitor;

	protected IPathVisitor Visitor => _visitor;

	public BasePathVisitorTraverser(IPathVisitor visitor)
	{
		_visitor = visitor;
	}

	public virtual void Accept(Path p)
	{
		_visitor.Visit(p);
		Geometry data = p.Data;
		PathGeometry val = (PathGeometry)(object)((data is PathGeometry) ? data : null);
		if (val != null)
		{
			Accept(val);
		}
		else if (p.Data != null)
		{
			Accept(p.Data);
		}
	}

	public virtual void Accept(PathGeometry geometry)
	{
		_visitor.Visit(geometry);
		foreach (PathFigure item in (PresentationFrameworkCollection<PathFigure>)(object)geometry.Figures)
		{
			Accept(item);
		}
	}

	public virtual void Accept(Geometry geometry)
	{
		_visitor.Visit(geometry);
	}

	public virtual void Accept(PathFigure figure)
	{
		_visitor.Visit(figure);
		foreach (PathSegment item in (PresentationFrameworkCollection<PathSegment>)(object)figure.Segments)
		{
			LineSegment val = (LineSegment)(object)((item is LineSegment) ? item : null);
			if (val != null)
			{
				Accept(val);
				continue;
			}
			PolyLineSegment val2 = (PolyLineSegment)(object)((item is PolyLineSegment) ? item : null);
			if (val2 != null)
			{
				Accept(val2);
				continue;
			}
			QuadraticBezierSegment val3 = (QuadraticBezierSegment)(object)((item is QuadraticBezierSegment) ? item : null);
			if (val3 != null)
			{
				Accept(val3);
				continue;
			}
			BezierSegment val4 = (BezierSegment)(object)((item is BezierSegment) ? item : null);
			if (val4 != null)
			{
				Accept(val4);
				continue;
			}
			ArcSegment val5 = (ArcSegment)(object)((item is ArcSegment) ? item : null);
			if (val5 != null)
			{
				Accept(val5);
			}
		}
	}

	public virtual void Accept(PolyLineSegment segment)
	{
		_visitor.Visit(segment);
	}

	public virtual void Accept(LineSegment segment)
	{
		_visitor.Visit(segment);
	}

	public virtual void Accept(QuadraticBezierSegment segment)
	{
		_visitor.Visit(segment);
	}

	public virtual void Accept(BezierSegment segment)
	{
		_visitor.Visit(segment);
	}

	public virtual void Accept(ArcSegment segment)
	{
		_visitor.Visit(segment);
	}
}
