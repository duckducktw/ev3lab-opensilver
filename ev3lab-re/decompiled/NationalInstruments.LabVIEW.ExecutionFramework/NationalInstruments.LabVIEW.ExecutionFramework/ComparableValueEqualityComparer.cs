using System;
using System.Collections.Generic;

namespace NationalInstruments.LabVIEW.ExecutionFramework;

public class ComparableValueEqualityComparer<T> : IEqualityComparer<T> where T : struct, IComparable<T>
{
	public bool Equals(T x, T y)
	{
		return x.CompareTo(y) == 0;
	}

	public int GetHashCode(T obj)
	{
		return obj.GetHashCode();
	}
}
