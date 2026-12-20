using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

public struct WireRouteHint
{
	private WireRouteDirections _directions;

	private double _customValue;

	public static WireRouteHint AnyDirection => new WireRouteHint(WireRouteDirections.Any);

	public bool Custom => _directions == WireRouteDirections.Custom;

	public WireRouteDirections Directions => _directions;

	public double CustomValue => _customValue;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "dirs", Justification = "TODO")]
	public WireRouteHint(WireRouteDirections dirs)
	{
		_directions = dirs;
		_customValue = double.NaN;
	}

	public WireRouteHint(double customValue)
	{
		_directions = WireRouteDirections.Custom;
		_customValue = customValue;
	}

	public override bool Equals(object obj)
	{
		if (obj is WireRouteHint wireRouteHint)
		{
			if (_directions == wireRouteHint._directions)
			{
				return _customValue == wireRouteHint._customValue;
			}
			return false;
		}
		return base.Equals(obj);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "rhs", Justification = "TODO")]
	public static bool operator ==(WireRouteHint lhs, WireRouteHint rhs)
	{
		return lhs.Equals(rhs);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "rhs", Justification = "TODO")]
	public static bool operator !=(WireRouteHint lhs, WireRouteHint rhs)
	{
		return !lhs.Equals(rhs);
	}
}
