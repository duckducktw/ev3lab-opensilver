using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.WireRouting.HighTowerRouting;

[DebuggerDisplay("VerticalFace, X = {ConstantCoordinate}, YTop = {End1}, YBottom = {End2} ")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class VerticalFace : Face, IComparable<VerticalFace>
{
	internal double X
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

	internal double YBottom => End2;

	internal double YTop => End1;

	internal VerticalFace(double x, double top, double bottom, double deadSpace, double cushion, TunnelableWeight tunnelable, int weight, string ownerId)
		: base(x, top, bottom, tunnelable, weight, cushion, deadSpace, ownerId)
	{
	}

	internal VerticalFace()
	{
	}

	public int CompareTo(VerticalFace other)
	{
		if (other == null)
		{
			throw new ArgumentNullException("other");
		}
		if (X == other.X)
		{
			return 0;
		}
		if (X > other.X)
		{
			return 1;
		}
		return -1;
	}
}
