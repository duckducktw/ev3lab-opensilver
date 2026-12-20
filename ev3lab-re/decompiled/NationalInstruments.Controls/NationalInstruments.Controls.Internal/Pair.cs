using System;
using System.Collections.Generic;

namespace NationalInstruments.Controls.Internal;

internal static class Pair
{
	public static Pair<T1, T2> Create<T1, T2>(T1 item1, T2 item2)
	{
		return new Pair<T1, T2>(item1, item2);
	}

	public static KeyValuePair<TKey, TValue> CreateDictionary<TKey, TValue>(TKey key, TValue value)
	{
		return new KeyValuePair<TKey, TValue>(key, value);
	}
}
internal struct Pair<T1, T2>(T1 item1, T2 item2) : IEquatable<Pair<T1, T2>>
{
	private readonly T1 _privateBackingFieldForProperty_Item1 = item1;

	private readonly T2 _privateBackingFieldForProperty_Item2 = item2;

	public T1 Item1 => _privateBackingFieldForProperty_Item1;

	public T2 Item2 => _privateBackingFieldForProperty_Item2;

	public bool Equals(Pair<T1, T2> other)
	{
		if (EqualityComparer<T1>.Default.Equals(Item1, other.Item1))
		{
			return EqualityComparer<T2>.Default.Equals(Item2, other.Item2);
		}
		return false;
	}

	public static bool operator ==(Pair<T1, T2> left, Pair<T1, T2> right)
	{
		return EqualityComparer<Pair<T1, T2>>.Default.Equals(left, right);
	}

	public static bool operator !=(Pair<T1, T2> left, Pair<T1, T2> right)
	{
		return !EqualityComparer<Pair<T1, T2>>.Default.Equals(left, right);
	}

	public override bool Equals(object obj)
	{
		if (obj is Pair<T1, T2>)
		{
			return Equals((Pair<T1, T2>)obj);
		}
		return false;
	}

	public override int GetHashCode()
	{
		int hashCode = EqualityComparer<T1>.Default.GetHashCode(Item1);
		return ((hashCode << 5) + hashCode) ^ EqualityComparer<T2>.Default.GetHashCode(Item2);
	}
}
