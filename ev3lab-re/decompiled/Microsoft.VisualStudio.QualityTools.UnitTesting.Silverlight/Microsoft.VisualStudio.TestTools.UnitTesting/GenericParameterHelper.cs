using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.VisualStudio.TestTools.UnitTesting;

public class GenericParameterHelper : IComparable, IEnumerable
{
	private int m_data;

	private IList m_ienumerableStore;

	public int Data
	{
		get
		{
			return m_data;
		}
		set
		{
			m_data = value;
		}
	}

	public GenericParameterHelper()
	{
		Random random = new Random();
		Data = random.Next();
	}

	public GenericParameterHelper(int data)
	{
		Data = data;
	}

	public override bool Equals(object obj)
	{
		if (!(obj is GenericParameterHelper genericParameterHelper))
		{
			return false;
		}
		return Data == genericParameterHelper.Data;
	}

	public override int GetHashCode()
	{
		return Data.GetHashCode();
	}

	public int CompareTo(object obj)
	{
		if (obj is GenericParameterHelper genericParameterHelper)
		{
			return Data.CompareTo(genericParameterHelper.Data);
		}
		throw new NotSupportedException("GenericParameterHelper object is designed to compare to objects of GenericParameterHelper type only.");
	}

	public IEnumerator GetEnumerator()
	{
		int num = Data % 10;
		if (m_ienumerableStore == null)
		{
			m_ienumerableStore = new List<object>(num);
			for (int i = 0; i < num; i++)
			{
				m_ienumerableStore.Add(new object());
			}
		}
		return m_ienumerableStore.GetEnumerator();
	}

	public object Clone()
	{
		GenericParameterHelper genericParameterHelper = new GenericParameterHelper();
		genericParameterHelper.m_data = m_data;
		return genericParameterHelper;
	}
}
