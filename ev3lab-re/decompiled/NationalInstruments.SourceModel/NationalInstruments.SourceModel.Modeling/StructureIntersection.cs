using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

public struct StructureIntersection(DiagramPoint p, BorderNodeDocking docking, bool crossing, DiagramPoint lastPoint)
{
	private DiagramPoint _point = p;

	private BorderNodeDocking _docking = docking;

	private bool _crossing = crossing;

	private bool _originalPointSubstituted = false;

	private DiagramPoint _lastPoint = lastPoint;

	public DiagramPoint Point => _point;

	public bool OriginalPointSubstituted => _originalPointSubstituted;

	public BorderNodeDocking Docking => _docking;

	public bool Crossing => _crossing;

	public DiagramPoint LastPoint => _point;

	public override bool Equals(object obj)
	{
		if (obj is StructureIntersection structureIntersection)
		{
			if (_point == structureIntersection._point && _docking == structureIntersection._docking)
			{
				return _crossing == structureIntersection._crossing;
			}
			return false;
		}
		return base.Equals(obj);
	}

	public override int GetHashCode()
	{
		return _point.GetHashCode();
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "rhs", Justification = "TODO")]
	public static bool operator ==(StructureIntersection lhs, StructureIntersection rhs)
	{
		return lhs.Equals(rhs);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "rhs", Justification = "TODO")]
	public static bool operator !=(StructureIntersection lhs, StructureIntersection rhs)
	{
		return !lhs.Equals(rhs);
	}

	public static StructureIntersection ChangeOriginalPointSubstituted(StructureIntersection intersection, bool value)
	{
		intersection._originalPointSubstituted = value;
		return intersection;
	}
}
