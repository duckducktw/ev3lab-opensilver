using System.Diagnostics.CodeAnalysis;

namespace System.Windows;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
public struct RectOrthogonalDistance(double distance, RelativePositionOfPointToRectangle position, double perpendicularDistance) : IComparable<RectOrthogonalDistance>
{
	private double _distance = distance;

	private RelativePositionOfPointToRectangle _position = position;

	private double _perpendicualrDistance = perpendicularDistance;

	public double Distance => _distance;

	public RelativePositionOfPointToRectangle Position => _position;

	public double PerpendicularDistance => _perpendicualrDistance;

	public override bool Equals(object obj)
	{
		if (obj is RectOrthogonalDistance rectOrthogonalDistance)
		{
			if (_distance == rectOrthogonalDistance._distance && _position == rectOrthogonalDistance._position)
			{
				return _perpendicualrDistance == rectOrthogonalDistance._perpendicualrDistance;
			}
			return false;
		}
		return base.Equals(obj);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "rhs", Justification = "TODO")]
	public static bool operator ==(RectOrthogonalDistance lhs, RectOrthogonalDistance rhs)
	{
		return lhs.Equals(rhs);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "rhs", Justification = "TODO")]
	public static bool operator !=(RectOrthogonalDistance lhs, RectOrthogonalDistance rhs)
	{
		return !lhs.Equals(rhs);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "rhs", Justification = "TODO")]
	public static bool operator <(RectOrthogonalDistance lhs, RectOrthogonalDistance rhs)
	{
		return lhs.CompareTo(rhs) < 0;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "rhs", Justification = "TODO")]
	public static bool operator >(RectOrthogonalDistance lhs, RectOrthogonalDistance rhs)
	{
		return lhs.CompareTo(rhs) > 0;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public int CompareTo(RectOrthogonalDistance other)
	{
		bool flag = Position == RelativePositionOfPointToRectangle.None || Position == RelativePositionOfPointToRectangle.Left || Position == RelativePositionOfPointToRectangle.Right || Position == RelativePositionOfPointToRectangle.Top || Position == RelativePositionOfPointToRectangle.Bottom;
		bool flag2 = other.Position == RelativePositionOfPointToRectangle.None || other.Position == RelativePositionOfPointToRectangle.Left || other.Position == RelativePositionOfPointToRectangle.Right || other.Position == RelativePositionOfPointToRectangle.Top || other.Position == RelativePositionOfPointToRectangle.Bottom;
		if (flag == flag2)
		{
			if (Distance != other.Distance)
			{
				return Distance.CompareTo(other.Distance);
			}
			return PerpendicularDistance.CompareTo(other.PerpendicularDistance);
		}
		if (flag)
		{
			return -1;
		}
		return 1;
	}
}
