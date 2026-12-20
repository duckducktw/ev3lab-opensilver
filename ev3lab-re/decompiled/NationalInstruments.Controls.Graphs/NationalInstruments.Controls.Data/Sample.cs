using System;
using System.Collections.Generic;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Data;

public struct Sample<TIndexData, TSampleData>(TIndexData index, TSampleData value) : IEquatable<Sample<TIndexData, TSampleData>>
{
	private readonly TIndexData _privateBackingFieldForProperty_Index = index;

	private readonly TSampleData _privateBackingFieldForProperty_Value = value;

	public TIndexData Index => _privateBackingFieldForProperty_Index;

	public TSampleData Value => _privateBackingFieldForProperty_Value;

	public bool Equals(Sample<TIndexData, TSampleData> other)
	{
		if (EqualityComparer<TIndexData>.Default.Equals(Index, other.Index))
		{
			return EqualityComparer<TSampleData>.Default.Equals(Value, other.Value);
		}
		return false;
	}

	public static bool operator ==(Sample<TIndexData, TSampleData> left, Sample<TIndexData, TSampleData> right)
	{
		return EqualityComparer<Sample<TIndexData, TSampleData>>.Default.Equals(left, right);
	}

	public static bool operator !=(Sample<TIndexData, TSampleData> left, Sample<TIndexData, TSampleData> right)
	{
		return !EqualityComparer<Sample<TIndexData, TSampleData>>.Default.Equals(left, right);
	}

	public override bool Equals(object obj)
	{
		if (obj is Sample<TIndexData, TSampleData>)
		{
			return Equals((Sample<TIndexData, TSampleData>)obj);
		}
		return false;
	}

	public override int GetHashCode()
	{
		int hashCode = EqualityComparer<TIndexData>.Default.GetHashCode(Index);
		return ((hashCode << 5) + hashCode) ^ EqualityComparer<TSampleData>.Default.GetHashCode(Value);
	}

	public override string ToString()
	{
		return "Sample: Property={1}, Property={2}".FormatWithCurrentCulture(GetType().Name, Index, Value);
	}
}
