using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.WireRouting.HighTowerRouting;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class CrossingCoordinate : IComparable<CrossingCoordinate>
{
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF004:InstanceFieldsArePrefixedWithUnderscore", Justification = "TODO")]
	internal double Coordinate { get; set; }

	internal double StartCoordinate
	{
		get
		{
			if (Face == null)
			{
				return Coordinate;
			}
			return Face.ConstantCoordinate;
		}
	}

	internal double EndCoordinate
	{
		get
		{
			if (Face == null)
			{
				return Coordinate;
			}
			return Face.ConstantCoordinate + Face.FrontCushion;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF004:InstanceFieldsArePrefixedWithUnderscore", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	internal int Weight { get; set; }

	internal Face Face { get; private set; }

	public CrossingCoordinate(Face face)
	{
		Face = face;
		Coordinate = Face.ConstantCoordinate;
		Weight = Face.Weight;
	}

	public CrossingCoordinate(double coordinate)
	{
		Face = null;
		Coordinate = coordinate;
		Weight = 0;
	}

	public int CompareTo(CrossingCoordinate other)
	{
		if (other == null)
		{
			throw new ArgumentNullException("other");
		}
		double num = Coordinate - other.Coordinate;
		if (!(num < 0.0))
		{
			if (num != 0.0)
			{
				return 1;
			}
			return 0;
		}
		return -1;
	}
}
