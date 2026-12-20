using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.PropertyEditing.Design;

public class FilteredObservableCollection<T> : ICollection<T>, IEnumerable<T>, IEnumerable, INotifyCollectionChanged
{
	private IEnumerable<T> _sourceCollection;

	private Predicate<T> _filter;

	private readonly List<T> _storage;

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "value", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "index", Justification = "TODO")]
	public T this[int index]
	{
		get
		{
			return _storage[index];
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public int Count => _storage.Count;

	public bool IsReadOnly => true;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event NotifyCollectionChangedEventHandler CollectionChanged;

	public FilteredObservableCollection(IEnumerable<T> sourceCollection, Predicate<T> filter)
	{
		_filter = filter;
		if (filter == null)
		{
			_filter = NoFilter;
		}
		_sourceCollection = sourceCollection;
		ConnectSource();
		_storage = new List<T>(sourceCollection.Where((T item) => _filter(item)));
	}

	private static bool NoFilter(T t)
	{
		return true;
	}

	private void ConnectSource()
	{
		if (_sourceCollection is INotifyCollectionChanged notifyCollectionChanged)
		{
			notifyCollectionChanged.CollectionChanged += OnSourceCollectionChanged;
		}
	}

	private int TransformIndex(int sourceIndex)
	{
		int num = 0;
		IEnumerable<T> source = _sourceCollection.Take(sourceIndex);
		num = source.Where((T item) => _filter(item)).Count();
		return Math.Min(_storage.Count, num);
	}

	private void OnSourceCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Add:
		{
			IEnumerable<T> enumerable = from item in e.NewItems.OfType<T>()
				where _filter(item)
				select item;
			if (!enumerable.Any())
			{
				break;
			}
			int num = TransformIndex(e.NewStartingIndex);
			{
				foreach (T item in enumerable)
				{
					_storage.Insert(num, item);
					NotifyCollectionChangedEventArgs e3 = new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, item, num);
					RaiseCollectionChanged(e3);
					num++;
				}
				break;
			}
		}
		case NotifyCollectionChangedAction.Remove:
		{
			foreach (T oldItem in e.OldItems)
			{
				if (_filter(oldItem))
				{
					int index = _storage.IndexOf(oldItem);
					_storage.Remove(oldItem);
					NotifyCollectionChangedEventArgs e2 = new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, oldItem, index);
					RaiseCollectionChanged(e2);
				}
			}
			break;
		}
		default:
			_storage.Clear();
			SeedStorage();
			RaiseCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
			break;
		}
	}

	private void SeedStorage()
	{
		_storage.AddRange(_sourceCollection.Where((T item) => _filter(item)));
	}

	public IEnumerator<T> GetEnumerator()
	{
		return _storage.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	private void RaiseCollectionChanged(NotifyCollectionChangedEventArgs e)
	{
		CollectionChanged?.Invoke(this, e);
	}

	public int IndexOf(T item)
	{
		return _storage.IndexOf(item);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "item", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "index", Justification = "TODO")]
	public void Insert(int index, T item)
	{
		throw new NotSupportedException();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "index", Justification = "TODO")]
	public void RemoveAt(int index)
	{
		throw new NotSupportedException();
	}

	public void Add(T item)
	{
		throw new NotSupportedException();
	}

	public void Clear()
	{
		throw new NotSupportedException();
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
		throw new NotSupportedException();
	}
}
