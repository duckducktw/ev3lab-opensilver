using System;
using System.Collections.Generic;

namespace NationalInstruments.LabVIEW.ExecutionFramework;

public class ComparableClassEqualityComparer<T> : IEqualityComparer<T> where T : class, IComparable<T>
{
	public bool Equals(T x, T y)
	{
		if (x == null || y == null)
		{
			if (x == null)
			{
				return y == null;
			}
			return false;
		}
		return x.CompareTo(y) == 0;
	}

	public int GetHashCode(T obj)
	{
		return obj.GetHashCode();
	}
}
