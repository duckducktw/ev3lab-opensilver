using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.WireRouting.HighTowerRouting;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[DebuggerDisplay("HorizontalFace, Y = {ConstantCoordinate}, XLeft = {End1}, XRight = {End2} ")]
internal class HorizontalFace : Face, IComparable<HorizontalFace>
{
	internal double Y
	{
		get
		{
			return ConstantCoordinate;
		}
		set
		{
			ConstantCoordinate = value;
		}
	}

	internal double XRight => End2;

	internal double XLeft => End1;

	internal HorizontalFace(double y, double left, double right, double deadspace, double cushion, TunnelableWeight tunnelable, int weight, string ownerId)
		: base(y, left, right, tunnelable, weight, cushion, deadspace, ownerId)
	{
	}

	internal HorizontalFace()
	{
	}

	public int CompareTo(HorizontalFace other)
	{
		if (other == null)
		{
			throw new ArgumentNullException("other");
		}
		if (Y == other.Y)
		{
			return 0;
		}
		if (Y > other.Y)
		{
			return 1;
		}
		return -1;
	}
}
