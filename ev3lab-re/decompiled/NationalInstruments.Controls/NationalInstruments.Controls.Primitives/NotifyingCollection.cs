using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

[DebuggerTypeProxy(typeof(CollectionDebugView))]
public class NotifyingCollection<T> : DependencyObject, IFreezable, IList<T>, ICollection<T>, IEnumerable<T>, IList, ICollection, IEnumerable, INotifyCollectionChanging, INotifyCollectionChanged, INotifyPropertyChanged
{
	internal const string CountPropertyName = "Count";

	internal const string IndexerPropertyName = "Item[]";

	private RemovingItemsList _privateBackingFieldForProperty_RemovingItems;

	private bool _privateBackingFieldForProperty_IsFrozen;

	private EventHandler _privateBackingFieldForEvent_SubpropertyChanged;

	private readonly List<T> _items;

	private readonly ScopedFlag _collectionChanging = new ScopedFlag("Notifying Collection Changing");

	private EventHandler<NotifyCollectionChangingEventArgs> _collectionChangingHandler;

	private NotifyCollectionChangedEventHandler _collectionChangedHandler;

	private PropertyChangedEventHandler _propertyChangedHandler;

	private RemovingItemsList RemovingItems
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_RemovingItems, null))
			{
				RemovingItems = new RemovingItemsList(_items);
			}
			return _privateBackingFieldForProperty_RemovingItems;
		}
		set
		{
			if (!EqualityComparer<RemovingItemsList>.Default.Equals(_privateBackingFieldForProperty_RemovingItems, value))
			{
				_privateBackingFieldForProperty_RemovingItems = value;
			}
		}
	}

	public bool IsFrozen => _privateBackingFieldForProperty_IsFrozen;

	public int Count => _items.Count;

	public virtual T this[int index]
	{
		get
		{
			return _items[index];
		}
		set
		{
			index.GuardParam("index").IndexInRange(Count);
			ChangeItems(index, 1, new T[1] { value });
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Child classes should never call this")]
	bool IList.IsFixedSize => false;

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Child classes should never call this")]
	bool IList.IsReadOnly => IsFrozen;

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Child classes should never call this")]
	bool ICollection<T>.IsReadOnly => IsFrozen;

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Child classes should never call this")]
	bool ICollection.IsSynchronized => false;

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Child classes should never call this")]
	object ICollection.SyncRoot => null;

	object IList.this[int index]
	{
		get
		{
			return this[index];
		}
		set
		{
			index.GuardParam("index").IndexInRange(Count);
			T value2 = GuardValueObjectParameter(value);
			this[index] = value2;
		}
	}

	event EventHandler IFreezable.SubpropertyChanged
	{
		add
		{
			if (!IsFrozen)
			{
				_privateBackingFieldForEvent_SubpropertyChanged = (EventHandler)Delegate.Combine(_privateBackingFieldForEvent_SubpropertyChanged, value);
			}
		}
		remove
		{
			if (!IsFrozen)
			{
				_privateBackingFieldForEvent_SubpropertyChanged = (EventHandler)Delegate.Remove(_privateBackingFieldForEvent_SubpropertyChanged, value);
			}
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event EventHandler<NotifyCollectionChangingEventArgs> CollectionChanging
	{
		add
		{
			_collectionChangingHandler = (EventHandler<NotifyCollectionChangingEventArgs>)Delegate.Combine(_collectionChangingHandler, value);
		}
		remove
		{
			_collectionChangingHandler = (EventHandler<NotifyCollectionChangingEventArgs>)Delegate.Remove(_collectionChangingHandler, value);
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Event registration does not need to go through children.")]
	event NotifyCollectionChangedEventHandler INotifyCollectionChanged.CollectionChanged
	{
		add
		{
			_collectionChangedHandler = (NotifyCollectionChangedEventHandler)Delegate.Combine(_collectionChangedHandler, value);
		}
		remove
		{
			_collectionChangedHandler = (NotifyCollectionChangedEventHandler)Delegate.Remove(_collectionChangedHandler, value);
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Event registration does not need to go through children.")]
	event PropertyChangedEventHandler INotifyPropertyChanged.PropertyChanged
	{
		add
		{
			_propertyChangedHandler = (PropertyChangedEventHandler)Delegate.Combine(_propertyChangedHandler, value);
		}
		remove
		{
			_propertyChangedHandler = (PropertyChangedEventHandler)Delegate.Remove(_propertyChangedHandler, value);
		}
	}

	public void Freeze()
	{
		if (!IsFrozen)
		{
			OnFreeze();
			FreezeProperties();
			_privateBackingFieldForEvent_SubpropertyChanged = null;
			_privateBackingFieldForProperty_IsFrozen = true;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "Implemented as part of SL Freezable pattern.")]
	protected virtual void FreezeProperties()
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1030:UseEventsWhereAppropriate", Justification = "Supports the SubpropertyChanged event.")]
	protected void OnSubpropertyChanged()
	{
		EventHandler privateBackingFieldForEvent_SubpropertyChanged = _privateBackingFieldForEvent_SubpropertyChanged;
		if (!object.ReferenceEquals(privateBackingFieldForEvent_SubpropertyChanged, null))
		{
			privateBackingFieldForEvent_SubpropertyChanged(this, EventArgs.Empty);
		}
	}

	public NotifyingCollection()
	{
		_items = new List<T>();
	}

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors", Justification = "TODO")]
	public NotifyingCollection(IEnumerable<T> collection)
		: this()
	{
		AddRange(collection);
	}

	public override string ToString()
	{
		return "{0}: Count={1}".FormatWithCurrentCulture(((object)this).GetType().GetDisplayName(), Count);
	}

	public void Add(T item)
	{
		ChangeItems(Count, 0, new T[1] { item });
	}

	public void AddRange(IEnumerable<T> newItems)
	{
		newItems.GuardParam("newItems").NotNull();
		ChangeItems(Count, 0, newItems.ToArray());
	}

	public void Clear()
	{
		ChangeItems(0, Count, null);
	}

	public bool Contains(T item)
	{
		return _items.Contains(item);
	}

	public void CopyTo(T[] array, int arrayIndex)
	{
		_items.CopyTo(array, arrayIndex);
	}

	public IEnumerator<T> GetEnumerator()
	{
		return _items.GetEnumerator();
	}

	public int IndexOf(T item)
	{
		return _items.IndexOf(item);
	}

	public void Insert(int index, T item)
	{
		index.GuardParam("index").InsertIndexInRange(Count);
		ChangeItems(index, 0, new T[1] { item });
	}

	public void InsertRange(int index, IEnumerable<T> newItems)
	{
		index.GuardParam("index").InsertIndexInRange(Count);
		newItems.GuardParam("newItems").NotNull();
		ChangeItems(index, 0, newItems.ToArray());
	}

	public void ReplaceAll(IEnumerable<T> newItems)
	{
		newItems.GuardParam("newItems").NotNull();
		ChangeItems(0, _items.Count, newItems.ToArray());
	}

	public void ReplaceRange(int index, int count, IEnumerable<T> newItems)
	{
		index.GuardParam("index").InsertIndexInRange(Count);
		count.GuardParam("count").NonNegative().IsInRange(index + count <= Count, "Value must be within the bounds of the collection.", new object[0]);
		newItems.GuardParam("newItems").NotNull();
		ChangeItems(index, count, newItems.ToArray());
	}

	public bool Remove(T item)
	{
		int index = _items.IndexOf(item);
		return ChangeItems(index, 1, null);
	}

	public void RemoveAt(int index)
	{
		index.GuardParam("index").IndexInRange(Count);
		ChangeItems(index, 1, null);
	}

	public void RemoveRange(int index, int count)
	{
		index.GuardParam("index").IndexInRange(Count);
		count.GuardParam("count").NonNegative().IsInRange(index + count <= Count, "Value must be within the bounds of the collection.", new object[0]);
		ChangeItems(index, count, null);
	}

	protected bool ChangeItems(int index, int removeCount, T[] newItems)
	{
		NIValidation.GuardCondition(!_collectionChanging.IsSet, "An observable collection cannot be modified during a change event.", new object[0]);
		using (_collectionChanging.SetFlag())
		{
			this.WritePreamble();
			newItems = newItems ?? Default<T>.EmptyArray;
			bool result = index >= 0 && (removeCount > 0 || newItems.Length > 0) && ChangeItemsCore(index, removeCount, newItems);
			WritePostscript();
			return result;
		}
	}

	protected virtual bool ChangeItemsCore(int index, int removeCount, T[] newItems)
	{
		NIValidation.GuardCondition(_collectionChanging.IsSet, "ChangeItemsCore cannot be called outside ChangeItems.", new object[0]);
		Action action = OnCollectionChanging(index, removeCount, newItems);
		NotifyCollectionChangedEventHandler collectionChangedHandler = _collectionChangedHandler;
		T[] oldItems = UpdateItems(collectionChangedHandler != null, index, removeCount, newItems);
		action?.Invoke();
		OnCollectionChanged(collectionChangedHandler, newItems, oldItems, index);
		OnPropertyChanged("Item[]");
		if (removeCount != newItems.Length)
		{
			OnPropertyChanged("Count");
		}
		return true;
	}

	private void OnFreeze()
	{
		_items.OfType<IFreezable>().ForEach((IFreezable f) =>
		{
			f.Freeze();
		});
	}

	protected void WritePostscript()
	{
		OnSubpropertyChanged();
	}

	int IList.Add(object value)
	{
		T item = GuardValueObjectParameter(value);
		Add(item);
		return Count - 1;
	}

	bool IList.Contains(object value)
	{
		T item = GuardValueObjectParameter(value);
		return Contains(item);
	}

	int IList.IndexOf(object value)
	{
		T item = GuardValueObjectParameter(value);
		return IndexOf(item);
	}

	void IList.Insert(int index, object value)
	{
		index.GuardParam("index").InsertIndexInRange(Count);
		T item = GuardValueObjectParameter(value);
		Insert(index, item);
	}

	void IList.Remove(object value)
	{
		T item = GuardValueObjectParameter(value);
		Remove(item);
	}

	void ICollection.CopyTo(Array array, int index)
	{
		((ICollection)_items).CopyTo(array, index);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	private static T GuardValueObjectParameter(object value)
	{
		if (!object.ReferenceEquals(value, null))
		{
			return value.GuardParam("value").Is<T>().Value;
		}
		return default;
	}

	private T[] UpdateItems(bool saveOldItems, int index, int removeCount, T[] newItems)
	{
		T[] array;
		if (saveOldItems)
		{
			array = new T[removeCount];
			_items.CopyTo(index, array, 0, removeCount);
		}
		else
		{
			array = null;
		}
		_items.RemoveRange(index, removeCount);
		_items.InsertRange(index, newItems);
		return array;
	}

	private Action OnCollectionChanging(int index, int removeCount, IList newItems)
	{
		EventHandler<NotifyCollectionChangingEventArgs> collectionChangingHandler = _collectionChangingHandler;
		if (!object.ReferenceEquals(collectionChangingHandler, null))
		{
			using (RemovingItems.SetRange(index, removeCount))
			{
				NotifyCollectionChangingEventArgs e = NotifyCollectionChangingEventArgs.Create(newItems, RemovingItems, index, out var retrieveChangeCompleteCallbacks);
				collectionChangingHandler(this, e);
				return retrieveChangeCompleteCallbacks();
			}
		}
		return null;
	}

	private void OnPropertyChanged(string propertyName)
	{
		PropertyChangedEventHandler propertyChangedHandler = _propertyChangedHandler;
		if (!object.ReferenceEquals(propertyChangedHandler, null))
		{
			PropertyChangedEventArgs e = new PropertyChangedEventArgs(propertyName);
			propertyChangedHandler(this, e);
		}
	}

	private void OnCollectionChanged(NotifyCollectionChangedEventHandler handler, IList newItems, IList oldItems, int index)
	{
		if (!object.ReferenceEquals(handler, null))
		{
			int num = Math.Min(newItems.Count, oldItems.Count);
			for (int i = 0; i < num; i++)
			{
				handler(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Replace, newItems[i], oldItems[i], index + i));
			}
			for (int j = oldItems.Count; j < newItems.Count; j++)
			{
				handler(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, newItems[j], index + j));
			}
			for (int k = newItems.Count; k < oldItems.Count; k++)
			{
				handler(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, oldItems[k], index + k));
			}
		}
	}
}
