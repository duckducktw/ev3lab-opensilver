using System;
using System.Collections.Generic;
using System.Linq;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public class TypeArrayToTDictionary<T> : Dictionary<Type[], T>
{
	private class TypeArrayComparer : IEqualityComparer<Type[]>
	{
		public bool Equals(Type[] x, Type[] y)
		{
			return Enumerable.SequenceEqual(x, y);
		}

		public int GetHashCode(Type[] obj)
		{
			int num = 0;
			foreach (Type type in obj)
			{
				num += type.GetHashCode();
			}
			return num;
		}
	}

	public TypeArrayToTDictionary()
		: base((IEqualityComparer<Type[]>?)new TypeArrayComparer())
	{
	}
}
