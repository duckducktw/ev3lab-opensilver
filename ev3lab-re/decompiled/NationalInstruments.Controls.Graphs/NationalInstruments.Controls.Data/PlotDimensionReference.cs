using System;
using System.Collections.Generic;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Data;

public struct PlotDimensionReference : IEquatable<PlotDimensionReference>
{
	private readonly int _privateBackingFieldForProperty_PlotIndex;

	private readonly int _privateBackingFieldForProperty_Dimension;

	public int PlotIndex => _privateBackingFieldForProperty_PlotIndex;

	public int Dimension => _privateBackingFieldForProperty_Dimension;

	public PlotDimensionReference(int plotIndex, int dimension)
	{
		plotIndex.GuardParam("plotIndex").IsInRange(plotIndex >= 0, "Plot index must be greater than or equal to zero.", new object[0]);
		dimension.GuardParam("dimension").IsInRange(dimension >= 0, "Dimension must be greater than or equal to zero.", new object[0]);
		_privateBackingFieldForProperty_PlotIndex = plotIndex;
		_privateBackingFieldForProperty_Dimension = dimension;
	}

	public bool Equals(PlotDimensionReference other)
	{
		if (EqualityComparer<int>.Default.Equals(PlotIndex, other.PlotIndex))
		{
			return EqualityComparer<int>.Default.Equals(Dimension, other.Dimension);
		}
		return false;
	}

	public static bool operator ==(PlotDimensionReference left, PlotDimensionReference right)
	{
		return EqualityComparer<PlotDimensionReference>.Default.Equals(left, right);
	}

	public static bool operator !=(PlotDimensionReference left, PlotDimensionReference right)
	{
		return !EqualityComparer<PlotDimensionReference>.Default.Equals(left, right);
	}

	public override bool Equals(object obj)
	{
		if (obj is PlotDimensionReference)
		{
			return Equals((PlotDimensionReference)obj);
		}
		return false;
	}

	public override int GetHashCode()
	{
		int hashCode = EqualityComparer<int>.Default.GetHashCode(PlotIndex);
		return ((hashCode << 5) + hashCode) ^ EqualityComparer<int>.Default.GetHashCode(Dimension);
	}

	public override string ToString()
	{
		return "{0}: PlotIndex={1}, Dimension={2}".FormatWithCurrentCulture(GetType().Name, PlotIndex, Dimension);
	}
}
