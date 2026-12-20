using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives.Regions.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives.Regions;

public sealed class RegionLayoutDefinitionCollection : IList<RegionLayoutDefinition>, ICollection<RegionLayoutDefinition>, IEnumerable<RegionLayoutDefinition>, IList, ICollection, IEnumerable
{
	private readonly List<RegionLayoutDefinition> _list = new List<RegionLayoutDefinition>();

	private readonly IRegionPanel _parent;

	public int Count => _list.Count;

	public RegionLayoutDefinition this[int index]
	{
		get
		{
			return _list[index];
		}
		set
		{
			value.GuardParam("value").NotNull();
			RegionLayoutDefinition child = _list[index];
			ConnectChild(value);
			DisconnectChild(child);
			_list[index] = value;
		}
	}

	bool IList.IsFixedSize => List.IsFixedSize;

	bool IList.IsReadOnly => List.IsReadOnly;

	object IList.this[int index]
	{
		get
		{
			return this[index];
		}
		set
		{
			RegionLayoutDefinition value2 = VerifyDefinition(value);
			this[index] = value2;
		}
	}

	bool ICollection<RegionLayoutDefinition>.IsReadOnly => List.IsReadOnly;

	bool ICollection.IsSynchronized => List.IsSynchronized;

	object ICollection.SyncRoot => List.SyncRoot;

	private IList List => _list;

	public void Add(RegionLayoutDefinition item)
	{
		item.GuardParam("item").NotNull();
		ConnectChild(item);
		_list.Add(item);
	}

	public void Clear()
	{
		_ = _list.Count;
		_list.ForEach(DisconnectChild);
		_list.Clear();
	}

	public bool Contains(RegionLayoutDefinition item)
	{
		return _list.Contains(item);
	}

	public void CopyTo(RegionLayoutDefinition[] array, int arrayIndex)
	{
		_list.CopyTo(array, arrayIndex);
	}

	public int IndexOf(RegionLayoutDefinition item)
	{
		return _list.IndexOf(item);
	}

	public void Insert(int index, RegionLayoutDefinition item)
	{
		index.GuardParam("index").InsertIndexInRange(_list.Count);
		item.GuardParam("item").NotNull();
		ConnectChild(item);
		_list.Insert(index, item);
	}

	public bool Remove(RegionLayoutDefinition item)
	{
		item.GuardParam("item").NotNull();
		bool flag = _list.Remove(item);
		if (flag)
		{
			DisconnectChild(item);
		}
		return flag;
	}

	public void RemoveAt(int index)
	{
		RegionLayoutDefinition child = _list[index];
		DisconnectChild(child);
		_list.RemoveAt(index);
	}

	public IEnumerator<RegionLayoutDefinition> GetEnumerator()
	{
		return _list.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	int IList.Add(object value)
	{
		RegionLayoutDefinition item = VerifyDefinition(value);
		Add(item);
		return Count - 1;
	}

	bool IList.Contains(object value)
	{
		return Contains(value as RegionLayoutDefinition);
	}

	int IList.IndexOf(object value)
	{
		return IndexOf(value as RegionLayoutDefinition);
	}

	void IList.Insert(int index, object value)
	{
		RegionLayoutDefinition item = VerifyDefinition(value);
		Insert(index, item);
	}

	void IList.Remove(object value)
	{
		value.GuardParam("value").NotNull();
		if (value is RegionLayoutDefinition item)
		{
			Remove(item);
		}
	}

	void ICollection.CopyTo(Array array, int index)
	{
		List.CopyTo(array, index);
	}

	internal RegionLayoutDefinitionCollection(IRegionPanel parent)
	{
		_parent = parent;
	}

	private void ConnectChild(RegionLayoutDefinition child)
	{
		child.GuardValue("child").Satisfies(child.Owner == null, "Layout definition is already the child of another region.", new object[0]);
		child.Owner = _parent;
		_parent.AddDefinition(child);
	}

	private void DisconnectChild(RegionLayoutDefinition child)
	{
		_parent.RemoveDefinition(child);
		child.Owner = null;
		((FrameworkElement)child).DataContext = null;
	}

	private static RegionLayoutDefinition VerifyDefinition(object value)
	{
		return value.GuardParam("value").NotNull().Is<RegionLayoutDefinition>()
			.Value;
	}
}
