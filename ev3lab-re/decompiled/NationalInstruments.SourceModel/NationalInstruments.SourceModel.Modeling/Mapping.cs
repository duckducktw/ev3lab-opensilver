using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

public struct Mapping<T>
{
	private T _from;

	private T _to;

	private double _weight;

	public T From => _from;

	public T To => _to;

	public double Weight => _weight;

	public Mapping(T from, T to)
	{
		_from = from;
		_to = to;
		_weight = double.NaN;
	}

	public Mapping(T from, T to, double weight)
	{
		_from = from;
		_to = to;
		_weight = weight;
	}

	public override bool Equals(object obj)
	{
		if (obj is Mapping<T> mapping)
		{
			ref T reference = ref _from;
			object obj2 = mapping._from;
			if (reference.Equals(obj2))
			{
				ref T to = ref _to;
				object obj3 = mapping._to;
				if (to.Equals(obj3))
				{
					return _weight == mapping._weight;
				}
			}
			return false;
		}
		return ((ValueType)this).Equals(obj);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "rhs", Justification = "TODO")]
	public static bool operator ==(Mapping<T> lhs, Mapping<T> rhs)
	{
		return lhs.Equals(rhs);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "rhs", Justification = "TODO")]
	public static bool operator !=(Mapping<T> lhs, Mapping<T> rhs)
	{
		return !lhs.Equals(rhs);
	}

	public override int GetHashCode()
	{
		return _from.GetHashCode();
	}
}
