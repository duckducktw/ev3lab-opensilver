using System;
using System.Collections;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal sealed class RemovingItemsList : IList, ICollection, IEnumerable
{
	private readonly IList _list;

	private readonly ScopedVariable<int> _offset = new ScopedVariable<int>("Removing Items List Offset", -1);

	private int _count;

	public int Count
	{
		get
		{
			if (!_offset.IsSet)
			{
				return 0;
			}
			return _count;
		}
	}

	public bool IsReadOnly => true;

	bool IList.IsFixedSize => _list.IsFixedSize;

	bool ICollection.IsSynchronized => _list.IsSynchronized;

	object ICollection.SyncRoot => _list.SyncRoot;

	public object this[int index]
	{
		get
		{
			int listIndex = GetListIndex(index);
			index.GuardParam("index").IndexInRange(_count);
			return _list[listIndex];
		}
		set
		{
			throw ExceptionBuilderBase.NotSupported();
		}
	}

	public RemovingItemsList(IList list)
	{
		_list = list;
	}

	public IDisposable SetRange(int index, int count)
	{
		_count = count;
		return _offset.SetValue(index);
	}

	public override string ToString()
	{
		if (!_offset.IsSet)
		{
			return "Invalid";
		}
		return "Count = {0}".FormatWithCurrentCulture(Count);
	}

	public void CopyTo(Array array, int index)
	{
		GuardAccessible();
		array.GuardParam("array").NotNull();
		index.GuardParam("index").NonNegative().CopyToSufficientSize(array.Length, Count);
		for (int i = 0; i < _count; i++)
		{
			array.SetValue(this[i], i + index);
		}
	}

	public bool Contains(object value)
	{
		GuardAccessible();
		return IndexOf(value) >= 0;
	}

	public int IndexOf(object value)
	{
		GuardAccessible();
		int num = _list.IndexOf(value);
		int value2 = _offset.Value;
		if (num >= value2 && num < value2 + _count)
		{
			return num - value2;
		}
		return -1;
	}

	public IEnumerator GetEnumerator()
	{
		GuardAccessible();
		return GetEnumeratorCore();
	}

	int IList.Add(object value)
	{
		throw ExceptionBuilderBase.NotSupported();
	}

	void IList.Clear()
	{
		throw ExceptionBuilderBase.NotSupported();
	}

	void IList.Insert(int index, object value)
	{
		throw ExceptionBuilderBase.NotSupported();
	}

	void IList.Remove(object value)
	{
		throw ExceptionBuilderBase.NotSupported();
	}

	void IList.RemoveAt(int index)
	{
		throw ExceptionBuilderBase.NotSupported();
	}

	private void GuardAccessible()
	{
		this.GuardValue("this").Satisfies(_offset.IsSet, "Removed items cannot be accessed outside of a collection change event.", new object[0]);
	}

	private int GetListIndex(int localIndex)
	{
		GuardAccessible();
		return localIndex + _offset.Value;
	}

	private IEnumerator GetEnumeratorCore()
	{
		for (int i = 0; i < _count; i++)
		{
			yield return this[i];
		}
	}
}
