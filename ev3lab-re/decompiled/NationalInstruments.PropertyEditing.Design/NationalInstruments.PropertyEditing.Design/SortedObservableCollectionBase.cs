using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.PropertyEditing.Design;

[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "TODO")]
public class SortedObservableCollectionBase<T, TKey> : ICollection<T>, IEnumerable<T>, IEnumerable, INotifyCollectionChanged
{
	private List<T> _storage;

	private Func<T, TKey> _keyGenerator;

	private IComparer<TKey> _comparer;

	public int Count => _storage.Count;

	public bool IsReadOnly => false;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event NotifyCollectionChangedEventHandler CollectionChanged;

	public SortedObservableCollectionBase(Func<T, TKey> keyGenerator, IComparer<TKey> comparer)
	{
		keyGenerator.VerifyArgumentIsNotNull("keyGenerator");
		comparer.VerifyArgumentIsNotNull("comparer");
		_storage = new List<T>();
		_keyGenerator = keyGenerator;
		_comparer = comparer;
	}

	public SortedObservableCollectionBase(Func<T, TKey> keyGenerator)
		: this(keyGenerator, (IComparer<TKey>)Comparer<TKey>.Default)
	{
	}

	private void NotifyCollectionChanged(NotifyCollectionChangedEventArgs e)
	{
		CollectionChanged?.Invoke(this, e);
	}

	private int FindAddIndex(T item)
	{
		int num = _storage.Count;
		int num2 = 0;
		TKey x = _keyGenerator(item);
		while (num2 < num)
		{
			int num3 = (num2 + num) / 2;
			TKey y = _keyGenerator(_storage[num3]);
			int num4 = _comparer.Compare(x, y);
			if (num4 < 0)
			{
				num = num3;
				continue;
			}
			if (num4 > 0)
			{
				num2 = num3 + 1;
				continue;
			}
			return num3;
		}
		return num;
	}

	public void Add(T item)
	{
		int index = AddCore(item);
		NotifyCollectionChangedEventArgs e = new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, item, index);
		NotifyCollectionChanged(e);
	}

	private int AddCore(T item)
	{
		int num = FindAddIndex(item);
		_storage.Insert(num, item);
		return num;
	}

	public void Clear()
	{
		_storage.Clear();
		NotifyCollectionChangedEventArgs e = new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset);
		NotifyCollectionChanged(e);
	}

	public bool Contains(T item)
	{
		return _storage.Contains(item);
	}

	public void CopyTo(T[] array, int arrayIndex)
	{
		_storage.CopyTo(array, arrayIndex);
	}

	public bool Remove(T item)
	{
		int num = _storage.IndexOf(item);
		if (num != -1)
		{
			_storage.RemoveAt(num);
			NotifyCollectionChangedEventArgs e = new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, item, num);
			NotifyCollectionChanged(e);
			return true;
		}
		return false;
	}

	public IEnumerator<T> GetEnumerator()
	{
		return _storage.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void AddMany(IEnumerable<T> items)
	{
		items.ForEach((T item) =>
		{
			AddCore(item);
		});
		NotifyCollectionChangedEventArgs e = new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset);
		NotifyCollectionChanged(e);
	}

	public bool RemoveMany(IEnumerable<T> items)
	{
		bool flag = false;
		foreach (T item in items)
		{
			flag |= _storage.Remove(item);
		}
		if (flag)
		{
			NotifyCollectionChangedEventArgs e = new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset);
			NotifyCollectionChanged(e);
		}
		return flag;
	}
}
