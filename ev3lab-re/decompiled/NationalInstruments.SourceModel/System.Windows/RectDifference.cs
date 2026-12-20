using System.Diagnostics.CodeAnalysis;

namespace System.Windows;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
public struct RectDifference(double x, double y, double width, double height)
{
	private double _x = x;

	private double _y = y;

	private double _width = width;

	private double _height = height;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "X", Justification = "TODO")]
	public double X => _x;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Y", Justification = "TODO")]
	public double Y => _y;

	public double Width => _width;

	public double Height => _height;

	public override bool Equals(object obj)
	{
		if (obj is RectDifference rectDifference)
		{
			if (_x == rectDifference._x && _y == rectDifference._y && _width == rectDifference._width)
			{
				return _height == rectDifference._height;
			}
			return false;
		}
		return base.Equals(obj);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "rhs", Justification = "TODO")]
	public static bool operator ==(RectDifference lhs, RectDifference rhs)
	{
		return lhs.Equals(rhs);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "rhs", Justification = "TODO")]
	public static bool operator !=(RectDifference lhs, RectDifference rhs)
	{
		return !lhs.Equals(rhs);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
