using System;
using System.Collections.Generic;

namespace NationalInstruments.X3.Base;

public class IComparerAroundComparison<T> : IComparer<T>
{
	private readonly Comparison<T> _comparison;

	public IComparerAroundComparison(Comparison<T> comparison)
	{
		_comparison = comparison;
	}

	public int Compare(T x, T y)
	{
		return _comparison(x, y);
	}
}
