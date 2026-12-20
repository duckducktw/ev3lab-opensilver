using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.SourceModel.Modeling;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(TypeFilteredCollectionDebugView<, >))]
public class TypeFilteredCollection<TFilteredElementType, TUnfilteredElementType> : IParentChildCollection<TFilteredElementType>, IList<TFilteredElementType>, INotifyCollectionChanged, ICollection<TFilteredElementType>, IEnumerable<TFilteredElementType>, IEnumerable, INotifyPropertyChanged, INotifyTransactedCollectionChanged, ITransactedCollectionEventFilter where TFilteredElementType : TUnfilteredElementType
{
	private readonly IParentChildCollection<TUnfilteredElementType> _unfilteredCollection;

	private List<TUnfilteredElementType> _playbackCollection;

	private TypeFilteredCollectionMode _mode;

	private NotifyCollectionChangedEventHandler _collectionChanged;

	private PropertyChangedEventHandler _propertyChanged;

	private bool _readOnly;

	public TFilteredElementType this[int index]
	{
		get
		{
			IList<TUnfilteredElementType> list = null;
			list = ((_mode != TypeFilteredCollectionMode.Normal) ? ((IList<TUnfilteredElementType>)_playbackCollection) : ((IList<TUnfilteredElementType>)_unfilteredCollection));
			int num = 0;
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i] is TFilteredElementType)
				{
					if (index == num)
					{
						return (TFilteredElementType)(object)list[i];
					}
					num++;
				}
			}
			throw new ArgumentOutOfRangeException("index");
		}
		set
		{
			throw new NotSupportedException("Cannot set a type filtered like this");
		}
	}

	public int Count
	{
		get
		{
			IList<TUnfilteredElementType> list = null;
			list = ((_mode != TypeFilteredCollectionMode.Normal) ? ((IList<TUnfilteredElementType>)_playbackCollection) : ((IList<TUnfilteredElementType>)_unfilteredCollection));
			int num = 0;
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i] is TFilteredElementType)
				{
					num++;
				}
			}
			return num;
		}
	}

	public bool IsReadOnly => _readOnly;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event EventHandler<TransactedCollectionChangedEventArgs> TransactedCollectionChanged;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event NotifyCollectionChangedEventHandler CollectionChanged
	{
		add
		{
			value.VerifyArgumentIsNotNull("value");
			_collectionChanged = (NotifyCollectionChangedEventHandler)Delegate.Combine(_collectionChanged, value);
		}
		remove
		{
			value.VerifyArgumentIsNotNull("value");
			_collectionChanged = (NotifyCollectionChangedEventHandler)Delegate.Remove(_collectionChanged, value);
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged
	{
		add
		{
			value.VerifyArgumentIsNotNull("value");
			_propertyChanged = (PropertyChangedEventHandler)Delegate.Combine(_propertyChanged, value);
		}
		remove
		{
			value.VerifyArgumentIsNotNull("value");
			_propertyChanged = (PropertyChangedEventHandler)Delegate.Remove(_propertyChanged, value);
		}
	}

	public TypeFilteredCollection(IParentChildCollection<TUnfilteredElementType> unfilteredCollection, bool readOnly)
	{
		_unfilteredCollection = unfilteredCollection;
		_readOnly = readOnly;
		if (_unfilteredCollection is INotifyTransactedCollectionChanged notifyTransactedCollectionChanged)
		{
			notifyTransactedCollectionChanged.TransactedCollectionChanged += OnTransactedCollectionChanged;
		}
	}

	public TypeFilteredCollection(IParentChildCollection<TUnfilteredElementType> unfilteredCollection)
		: this(unfilteredCollection, false)
	{
	}

	public int IndexOf(TFilteredElementType item)
	{
		IList<TUnfilteredElementType> list = null;
		list = ((_mode != TypeFilteredCollectionMode.Normal) ? ((IList<TUnfilteredElementType>)_playbackCollection) : ((IList<TUnfilteredElementType>)_unfilteredCollection));
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] is TFilteredElementType)
			{
				if (item.Equals(list[i]))
				{
					return num;
				}
				num++;
			}
		}
		return -1;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private int IndexOf(TFilteredElementType item, IList<TUnfilteredElementType> unfilteredCollection)
	{
		int num = 0;
		for (int i = 0; i < unfilteredCollection.Count; i++)
		{
			if (unfilteredCollection[i] is TFilteredElementType)
			{
				if (item.Equals(unfilteredCollection[i]))
				{
					return num;
				}
				num++;
			}
		}
		return -1;
	}

	public void Insert(int index, TFilteredElementType item)
	{
		if (_mode == TypeFilteredCollectionMode.Playback)
		{
			throw new InvalidOperationException("Cannot insert into collection while in playback mode");
		}
		if (_readOnly)
		{
			throw new NotSupportedException("The list is read-only");
		}
		int num = 0;
		int num2 = 0;
		bool flag = false;
		foreach (TUnfilteredElementType item2 in _unfilteredCollection)
		{
			if (item2 is TFilteredElementType)
			{
				if (num == index)
				{
					flag = true;
					_unfilteredCollection.Insert(num2, (TUnfilteredElementType)(object)item);
					break;
				}
				num++;
			}
			num2++;
		}
		if (!flag && index == num)
		{
			flag = true;
			_unfilteredCollection.Add((TUnfilteredElementType)(object)item);
		}
		if (!flag)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		OnCountChanged();
	}

	public void RemoveAt(int index)
	{
		if (_mode == TypeFilteredCollectionMode.Playback)
		{
			throw new InvalidOperationException("Cannot modify collection while in playback mode");
		}
		if (_readOnly)
		{
			throw new NotSupportedException("The list is read-only");
		}
		Remove(this[index]);
	}

	public void Add(TFilteredElementType item)
	{
		if (_mode == TypeFilteredCollectionMode.Playback)
		{
			throw new InvalidOperationException("Cannot insert into collection while in playback mode");
		}
		if (_readOnly)
		{
			throw new NotSupportedException("The collection is read-only");
		}
		_unfilteredCollection.Add((TUnfilteredElementType)(object)item);
		OnCountChanged();
	}

	public void Clear()
	{
		if (_mode == TypeFilteredCollectionMode.Playback)
		{
			throw new InvalidOperationException("Cannot modify collection while in playback mode");
		}
		if (_readOnly)
		{
			throw new NotSupportedException("The collection is read-only");
		}
		bool flag = false;
		foreach (TFilteredElementType item in _unfilteredCollection.OfType<TFilteredElementType>().ToList())
		{
			_unfilteredCollection.Remove((TUnfilteredElementType)(object)item);
			flag = true;
		}
		if (flag)
		{
			OnCountChanged();
		}
	}

	public bool Contains(TFilteredElementType item)
	{
		if (_mode == TypeFilteredCollectionMode.Normal)
		{
			return _unfilteredCollection.Contains((TUnfilteredElementType)(object)item);
		}
		return _playbackCollection.Contains((TUnfilteredElementType)(object)item);
	}

	public void CopyTo(TFilteredElementType[] array, int arrayIndex)
	{
		TFilteredElementType[] filteredArray = GetFilteredArray();
		if (arrayIndex >= 0 && arrayIndex + array.Length <= filteredArray.Length)
		{
			Array.Copy(filteredArray, 0, array, arrayIndex, array.Length);
		}
	}

	public bool Remove(TFilteredElementType item)
	{
		if (_mode == TypeFilteredCollectionMode.Playback)
		{
			throw new InvalidOperationException("Cannot modify collection while in playback mode");
		}
		if (_readOnly)
		{
			throw new NotSupportedException("The collection is read-only");
		}
		bool flag = _unfilteredCollection.Remove((TUnfilteredElementType)(object)item);
		if (flag)
		{
			OnCountChanged();
		}
		return flag;
	}

	public IEnumerator<TFilteredElementType> GetEnumerator()
	{
		IList<TUnfilteredElementType> list = null;
		list = ((_mode != TypeFilteredCollectionMode.Normal) ? ((IList<TUnfilteredElementType>)_playbackCollection) : ((IList<TUnfilteredElementType>)_unfilteredCollection));
		return (from element in list
			where element is TFilteredElementType
			select (TFilteredElementType)(object)element).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		IList<TUnfilteredElementType> list = null;
		list = ((_mode != TypeFilteredCollectionMode.Normal) ? ((IList<TUnfilteredElementType>)_playbackCollection) : ((IList<TUnfilteredElementType>)_unfilteredCollection));
		return (from element in list
			where element is TFilteredElementType
			select (TFilteredElementType)(object)element).GetEnumerator();
	}

	public bool IsAlias(TFilteredElementType item)
	{
		if (_mode == TypeFilteredCollectionMode.Playback)
		{
			throw new InvalidOperationException("this function is not supported in playback mode");
		}
		return _unfilteredCollection.IsAlias((TUnfilteredElementType)(object)item);
	}

	public bool IsChild(TFilteredElementType item)
	{
		if (_mode == TypeFilteredCollectionMode.Playback)
		{
			throw new InvalidOperationException("this function is not supported in playback mode");
		}
		return _unfilteredCollection.IsChild((TUnfilteredElementType)(object)item);
	}

	public void AddAlias(TFilteredElementType item)
	{
		if (_mode == TypeFilteredCollectionMode.Playback)
		{
			throw new InvalidOperationException("this function is not supported in playback mode");
		}
		_unfilteredCollection.AddAlias((TUnfilteredElementType)(object)item);
	}

	public void RemoveAlias(TFilteredElementType item)
	{
		if (_mode == TypeFilteredCollectionMode.Playback)
		{
			throw new InvalidOperationException("this function is not supported in playback mode");
		}
		_unfilteredCollection.RemoveAlias((TUnfilteredElementType)(object)item);
	}

	private TFilteredElementType[] GetFilteredArray()
	{
		IList<TUnfilteredElementType> list = null;
		list = ((_mode != TypeFilteredCollectionMode.Normal) ? ((IList<TUnfilteredElementType>)_playbackCollection) : ((IList<TUnfilteredElementType>)_unfilteredCollection));
		return (from element in list
			where element is TFilteredElementType
			select (TFilteredElementType)(object)element).ToArray();
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private TFilteredElementType[] GetFilteredArrayFromCollection(IList<TUnfilteredElementType> unfilteredCollection)
	{
		return (from element in unfilteredCollection
			where element is TFilteredElementType
			select (TFilteredElementType)(object)element).ToArray();
	}

	private void OnCountChanged()
	{
		_propertyChanged?.Invoke(this, new PropertyChangedEventArgs("Count"));
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private bool ContainsElementsOfOurType(NotifyCollectionChangedEventArgs e)
	{
		if (e.NewItems != null)
		{
			foreach (object newItem in e.NewItems)
			{
				if (newItem is TFilteredElementType)
				{
					return true;
				}
			}
		}
		if (e.OldItems != null)
		{
			foreach (object oldItem in e.OldItems)
			{
				if (oldItem is TFilteredElementType)
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool ModifyEvent(NotifyCollectionChangedEventArgs e, IList<TUnfilteredElementType> unfilteredCollection, out NotifyCollectionChangedEventArgs modifiedEvent)
	{
		List<object> list = new List<object>();
		int index = -1;
		int index2 = -1;
		if (e.NewItems != null)
		{
			TFilteredElementType val = default;
			foreach (object newItem in e.NewItems)
			{
				if (newItem is TFilteredElementType)
				{
					if (val == null)
					{
						val = (TFilteredElementType)newItem;
					}
					list.Add(newItem);
				}
			}
			if (val != null)
			{
				index = IndexOf(val, unfilteredCollection);
			}
		}
		List<object> list2 = new List<object>();
		if (e.OldItems != null)
		{
			foreach (object oldItem in e.OldItems)
			{
				if (oldItem is TFilteredElementType)
				{
					list2.Add(oldItem);
				}
			}
			if (list2.Count > 0)
			{
				index2 = IndexOf((TFilteredElementType)list2[0], unfilteredCollection);
			}
		}
		if (list.Count > 0 || list2.Count > 0)
		{
			switch (e.Action)
			{
			case NotifyCollectionChangedAction.Add:
				modifiedEvent = new NotifyCollectionChangedEventArgs(e.Action, list[0], index);
				break;
			case NotifyCollectionChangedAction.Remove:
				modifiedEvent = new NotifyCollectionChangedEventArgs(e.Action, list2[0], index2);
				break;
			case NotifyCollectionChangedAction.Replace:
				modifiedEvent = new NotifyCollectionChangedEventArgs(e.Action, list[0], list2[0], index);
				break;
			case NotifyCollectionChangedAction.Reset:
				modifiedEvent = new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset);
				break;
			default:
				modifiedEvent = null;
				break;
			}
			return true;
		}
		modifiedEvent = null;
		return false;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void DecrementEventIndex(NotifyCollectionChangedEventArgs e, out NotifyCollectionChangedEventArgs modifiedEvent)
	{
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Add:
			modifiedEvent = new NotifyCollectionChangedEventArgs(e.Action, e.NewItems[0], e.NewStartingIndex - 1);
			break;
		case NotifyCollectionChangedAction.Remove:
			modifiedEvent = new NotifyCollectionChangedEventArgs(e.Action, e.OldItems[0], e.OldStartingIndex - 1);
			break;
		case NotifyCollectionChangedAction.Replace:
			modifiedEvent = new NotifyCollectionChangedEventArgs(e.Action, e.NewItems[0], e.OldItems[0], e.NewStartingIndex - 1);
			break;
		case NotifyCollectionChangedAction.Reset:
			modifiedEvent = new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset);
			break;
		default:
			modifiedEvent = null;
			break;
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void BeginFilter(List<TransactedEventInfo> eventInfos)
	{
		if (_mode == TypeFilteredCollectionMode.Playback)
		{
			throw new InvalidOperationException("Mode should be normal before beginning to send out more events--a previous exception possibly occurred while notifying");
		}
		if (_playbackCollection != null)
		{
			throw new InvalidOperationException("Playback collection should be null before beginning to send out more events--a previous exception possibly occurred while notifying");
		}
		_mode = TypeFilteredCollectionMode.Playback;
		_playbackCollection = new List<TUnfilteredElementType>(_unfilteredCollection);
		NotifyCollectionChangedEventHandler collectionChanged = _collectionChanged;
		if (collectionChanged == null)
		{
			return;
		}
		List<RemoveAddPair> list = ComputeSkipIndices(eventInfos);
		UpdateEventIndices(eventInfos, list);
		List<int> list2 = list.SelectMany((RemoveAddPair p) => new int[2] { p.AddIndex, p.RemoveIndex }).ToList();
		for (int num = eventInfos.Count - 1; num >= 0; num--)
		{
			TransactedEventInfo transactedEventInfo = eventInfos[num];
			NotifyCollectionChangedEventArgs e = (NotifyCollectionChangedEventArgs)transactedEventInfo.Arguments;
			if (list2.Contains(num))
			{
				transactedEventInfo.Skip = true;
			}
			else if (e.Action == NotifyCollectionChangedAction.Add)
			{
				if (!ContainsElementsOfOurType(e))
				{
					transactedEventInfo.Ignore = true;
				}
				foreach (object newItem in e.NewItems)
				{
					_playbackCollection.Remove((TUnfilteredElementType)newItem);
				}
			}
			else if (e.Action == NotifyCollectionChangedAction.Remove)
			{
				int oldStartingIndex = e.OldStartingIndex;
				foreach (object oldItem in e.OldItems)
				{
					_playbackCollection.Insert(oldStartingIndex++, (TUnfilteredElementType)oldItem);
				}
				if (!ContainsElementsOfOurType(e))
				{
					transactedEventInfo.Ignore = true;
				}
			}
			else if (ContainsElementsOfOurType(e))
			{
				throw new InvalidOperationException("Only Add and Remove actions are handled by the type filtered collection--we need to implement another action");
			}
		}
	}

	private void UpdateEventIndices(List<TransactedEventInfo> eventInfos, List<RemoveAddPair> orderedSkipIndices)
	{
		List<int> list = new List<int>();
		foreach (RemoveAddPair orderedSkipIndex in orderedSkipIndices)
		{
			NotifyCollectionChangedEventArgs e = (NotifyCollectionChangedEventArgs)eventInfos[orderedSkipIndex.AddIndex].Arguments;
			int num = e.NewStartingIndex;
			for (int i = orderedSkipIndex.AddIndex + 1; i < orderedSkipIndex.RemoveIndex; i++)
			{
				if (list.Contains(i))
				{
					continue;
				}
				NotifyCollectionChangedEventArgs e2 = (NotifyCollectionChangedEventArgs)eventInfos[i].Arguments;
				int num2 = ((e2.OldItems != null) ? e2.OldStartingIndex : e2.NewStartingIndex);
				if (num2 > num)
				{
					if (e2.OldItems == null)
					{
						_ = e2.NewItems[0];
					}
					else
					{
						_ = e2.OldItems[0];
					}
					NotifyCollectionChangedEventArgs modifiedEvent = null;
					DecrementEventIndex(e2, out modifiedEvent);
					eventInfos[i].Arguments = modifiedEvent;
				}
				else if (e2.Action == NotifyCollectionChangedAction.Remove)
				{
					num--;
					if (num < 0)
					{
						throw new InvalidOperationException("Algorithmic error in computing notification event indices");
					}
				}
				else if (e2.Action == NotifyCollectionChangedAction.Add)
				{
					num++;
				}
			}
			list.Add(orderedSkipIndex.RemoveIndex);
		}
	}

	public void FilterEvent(TransactedEventInfo transactedEvent)
	{
		if (_mode != TypeFilteredCollectionMode.Playback)
		{
			throw new InvalidOperationException("Mode should be playback while filtering events--an exception possibly occurred while notifying");
		}
		NotifyCollectionChangedEventArgs e = (NotifyCollectionChangedEventArgs)transactedEvent.Arguments;
		if (transactedEvent.Skip)
		{
			return;
		}
		if (e.Action == NotifyCollectionChangedAction.Add)
		{
			int newStartingIndex = e.NewStartingIndex;
			foreach (object newItem in e.NewItems)
			{
				_playbackCollection.Insert(newStartingIndex++, (TUnfilteredElementType)newItem);
			}
			if (ContainsElementsOfOurType(e))
			{
				NotifyCollectionChangedEventArgs modifiedEvent = null;
				ModifyEvent(e, _playbackCollection, out modifiedEvent);
				transactedEvent.Arguments = modifiedEvent;
			}
		}
		else
		{
			if (e.Action != NotifyCollectionChangedAction.Remove)
			{
				return;
			}
			if (ContainsElementsOfOurType(e))
			{
				NotifyCollectionChangedEventArgs modifiedEvent2 = null;
				ModifyEvent(e, _playbackCollection, out modifiedEvent2);
				transactedEvent.Arguments = modifiedEvent2;
			}
			foreach (object oldItem in e.OldItems)
			{
				_playbackCollection.Remove((TUnfilteredElementType)oldItem);
			}
		}
	}

	public void EndFilter()
	{
		if (_mode != TypeFilteredCollectionMode.Playback)
		{
			throw new InvalidOperationException("Mode should be playback before ending filter events--an exception possibly occurred while notifying");
		}
		_mode = TypeFilteredCollectionMode.Normal;
		_playbackCollection = null;
	}

	private List<RemoveAddPair> ComputeSkipIndices(List<TransactedEventInfo> eventInfos)
	{
		List<RemoveAddPair> list = new List<RemoveAddPair>();
		for (int num = eventInfos.Count - 1; num >= 0; num--)
		{
			TransactedEventInfo transactedEventInfo = eventInfos[num];
			NotifyCollectionChangedEventArgs e = (NotifyCollectionChangedEventArgs)transactedEventInfo.Arguments;
			if (e.Action == NotifyCollectionChangedAction.Remove)
			{
				for (int num2 = num - 1; num2 >= 0; num2--)
				{
					NotifyCollectionChangedEventArgs e2 = (NotifyCollectionChangedEventArgs)eventInfos[num2].Arguments;
					if (e2.Action == NotifyCollectionChangedAction.Add && e2.NewItems[0] == e.OldItems[0])
					{
						list.Add(new RemoveAddPair
						{
							AddIndex = num2,
							RemoveIndex = num
						});
						break;
					}
				}
			}
		}
		SortIndicesByAdd(list);
		return list;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void SortIndicesByAdd(List<RemoveAddPair> indices)
	{
		indices.Sort(default(RemoveAddPair));
	}

	private void OnTransactedCollectionChanged(object sender, TransactedCollectionChangedEventArgs e)
	{
		if (TransactedCollectionChanged != null)
		{
			TransactedCollectionChanged(this, e);
		}
		NotifyCollectionChangedEventHandler collectionChanged = _collectionChanged;
		if (collectionChanged != null)
		{
			e.EventManager.EnqueueFilteredEvent(e.TransactionItem, e.EventArgs, (EventArgs a) =>
			{
				collectionChanged(this, (NotifyCollectionChangedEventArgs)a);
			}, this);
		}
	}
}
