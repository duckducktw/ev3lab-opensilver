using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives.Regions.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives.Regions;

public sealed class RegionChildrenCollection : IList<IRegionChild>, ICollection<IRegionChild>, IEnumerable<IRegionChild>, IList, ICollection, IEnumerable
{
	private readonly List<RegionChildLayoutInfo> _list = new List<RegionChildLayoutInfo>();

	private readonly IRegionPanel _parent;

	public int Count => _list.Count;

	public IRegionChild this[int index]
	{
		get
		{
			return _list[index].Child;
		}
		set
		{
			value.GuardParam("value").NotNull();
			DisconnectChild(index, _list[index]);
			RegionChildLayoutInfo regionChildLayoutInfo = new RegionChildLayoutInfo(value);
			ConnectChild(index, regionChildLayoutInfo);
			_list[index] = regionChildLayoutInfo;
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
			IRegionChild value2 = ToRegionChild(value);
			this[index] = value2;
		}
	}

	bool ICollection<IRegionChild>.IsReadOnly => List.IsReadOnly;

	bool ICollection.IsSynchronized => List.IsSynchronized;

	object ICollection.SyncRoot => List.SyncRoot;

	private IList List => _list;

	internal IEnumerable<RegionChildLayoutInfo> LayoutInfo => _list;

	public void Add(IRegionChild item)
	{
		item.GuardParam("item").NotNull();
		RegionChildLayoutInfo regionChildLayoutInfo = new RegionChildLayoutInfo(item);
		ConnectChild(_list.Count, regionChildLayoutInfo);
		_list.Add(regionChildLayoutInfo);
	}

	public UIElementHost AddElement(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		UIElementHost uIElementHost = new UIElementHost(element);
		Add(uIElementHost);
		return uIElementHost;
	}

	public void Clear()
	{
		_ = _list.Count;
		_list.ForEach((RegionChildLayoutInfo child) =>
		{
			DisconnectChild(0, child);
		});
		_list.Clear();
	}

	public bool Contains(IRegionChild item)
	{
		int num = IndexOf(item);
		return num >= 0;
	}

	public void CopyTo(IRegionChild[] array, int arrayIndex)
	{
		int count = Count;
		array.GuardParam("array").NotNull();
		arrayIndex.GuardParam("arrayIndex").NonNegative().CopyToSufficientSize(array.Length, count);
		for (int i = 0; i < count; i++)
		{
			int num = arrayIndex + i;
			array[num] = _list[i].Child;
		}
	}

	public int IndexOf(IRegionChild item)
	{
		return _list.IndexOf((RegionChildLayoutInfo info) => info.Child.Equals(item));
	}

	public void Insert(int index, IRegionChild item)
	{
		index.GuardParam("index").InsertIndexInRange(_list.Count);
		item.GuardParam("item").NotNull();
		RegionChildLayoutInfo regionChildLayoutInfo = new RegionChildLayoutInfo(item);
		ConnectChild(index, regionChildLayoutInfo);
		_list.Insert(index, regionChildLayoutInfo);
	}

	public bool Remove(IRegionChild item)
	{
		item.GuardParam("item").NotNull();
		int num = IndexOf(item);
		bool flag = num >= 0;
		if (flag)
		{
			RemoveAt(num);
		}
		return flag;
	}

	public void RemoveAt(int index)
	{
		RegionChildLayoutInfo info = _list[index];
		DisconnectChild(index, info);
		_list.RemoveAt(index);
	}

	int IList.Add(object value)
	{
		IRegionChild item = ToRegionChild(value);
		Add(item);
		return Count - 1;
	}

	bool IList.Contains(object value)
	{
		return Contains(value as IRegionChild);
	}

	int IList.IndexOf(object value)
	{
		return IndexOf(value as IRegionChild);
	}

	void IList.Insert(int index, object value)
	{
		IRegionChild item = ToRegionChild(value);
		Insert(index, item);
	}

	void IList.Remove(object value)
	{
		value.GuardParam("value").NotNull();
		if (value is IRegionChild item)
		{
			Remove(item);
		}
	}

	void ICollection.CopyTo(Array array, int index)
	{
		IRegionChild[] value = array.GuardParam("array").NotNull().Is<IRegionChild[]>()
			.Value;
		CopyTo(value, index);
	}

	public IEnumerator<IRegionChild> GetEnumerator()
	{
		foreach (RegionChildLayoutInfo info in _list)
		{
			yield return info.Child;
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	internal RegionChildrenCollection(IRegionPanel parent)
	{
		_parent = parent;
	}

	private void ConnectChild(int index, RegionChildLayoutInfo info)
	{
		IRegionChild child = info.Child;
		child.RegisterParent(_parent.Panel);
		_parent.AddChild(index, info);
	}

	private void DisconnectChild(int index, RegionChildLayoutInfo info)
	{
		IRegionChild child = info.Child;
		_parent.RemoveChild(index, info);
		child.UnregisterParent(_parent.Panel);
	}

	private static IRegionChild ToRegionChild(object value)
	{
		IRegionChild regionChild = (value as IRegionChild) ?? UIElementHost.TryHostValue(value);
		value.GuardParam("value").NotNull().Satisfies(regionChild != null, "Could not convert or wrap value of type {0} to an instance of {1}.", value.GetType(), typeof(IRegionChild).Name);
		return regionChild;
	}
}
