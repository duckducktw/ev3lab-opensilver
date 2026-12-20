using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling;

[DebuggerDisplay("DiagramPoint, Point = {Point}")]
public struct DiagramPoint : IEquatable<DiagramPoint>
{
	private Diagram _diagram;

	private Point _point;

	public Diagram Diagram => _diagram;

	public Point Point
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _point;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "InBounds", Justification = "TODO")]
	public bool InBounds
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			return _diagram.Contains(_point);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "InBounds", Justification = "TODO")]
	public bool InBoundsOfVisibleDiagramDescendant
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return _diagram != _diagram.PointToVisibleDiagram(_point);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "InBounds", Justification = "TODO")]
	public Diagram InBoundsVisibleDiagram
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			return _diagram.PointToVisibleDiagram(_point);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "p", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public DiagramPoint(Diagram d, Point p)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		_diagram = d;
		_point = p;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "y", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "x", Justification = "TODO")]
	public DiagramPoint(Diagram d, double x, double y)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		_diagram = d;
		_point = new Point(x, y);
	}

	public DiagramPoint TransformTo(Diagram otherDiagram)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (otherDiagram == _diagram)
		{
			return this;
		}
		return new DiagramPoint(otherDiagram, _diagram.TransformPoint(_point, otherDiagram));
	}

	public override bool Equals(object obj)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (obj is DiagramPoint diagramPoint)
		{
			if (diagramPoint._diagram == _diagram)
			{
				return diagramPoint._point == _point;
			}
			return false;
		}
		return base.Equals(obj);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public bool Equals(DiagramPoint other)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (other._diagram == _diagram)
		{
			return other._point == _point;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "rhs", Justification = "TODO")]
	public static bool operator ==(DiagramPoint lhs, DiagramPoint rhs)
	{
		return lhs.Equals(rhs);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "rhs", Justification = "TODO")]
	public static bool operator !=(DiagramPoint lhs, DiagramPoint rhs)
	{
		return !lhs.Equals(rhs);
	}
}
