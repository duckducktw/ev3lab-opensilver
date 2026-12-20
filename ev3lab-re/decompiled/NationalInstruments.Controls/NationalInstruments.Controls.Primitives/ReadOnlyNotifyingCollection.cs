using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public class ReadOnlyNotifyingCollection<T> : ReadOnlyCollection<T>, INotifyCollectionChanging, INotifyCollectionChanged, INotifyPropertyChanged
{
	private EventHandler<NotifyCollectionChangingEventArgs> _collectionChanging;

	private NotifyCollectionChangedEventHandler _collectionChanged;

	private PropertyChangedEventHandler _propertyChanged;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event EventHandler<NotifyCollectionChangingEventArgs> CollectionChanging
	{
		add
		{
			_collectionChanging = (EventHandler<NotifyCollectionChangingEventArgs>)Delegate.Combine(_collectionChanging, value);
		}
		remove
		{
			_collectionChanging = (EventHandler<NotifyCollectionChangingEventArgs>)Delegate.Remove(_collectionChanging, value);
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Event registration does not need to go through children.")]
	event NotifyCollectionChangedEventHandler INotifyCollectionChanged.CollectionChanged
	{
		add
		{
			_collectionChanged = (NotifyCollectionChangedEventHandler)Delegate.Combine(_collectionChanged, value);
		}
		remove
		{
			_collectionChanged = (NotifyCollectionChangedEventHandler)Delegate.Remove(_collectionChanged, value);
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Event registration does not need to go through children.")]
	event PropertyChangedEventHandler INotifyPropertyChanged.PropertyChanged
	{
		add
		{
			_propertyChanged = (PropertyChangedEventHandler)Delegate.Combine(_propertyChanged, value);
		}
		remove
		{
			_propertyChanged = (PropertyChangedEventHandler)Delegate.Remove(_propertyChanged, value);
		}
	}

	public ReadOnlyNotifyingCollection(NotifyingCollection<T> collection)
		: base((IList<T>)collection)
	{
		((INotifyCollectionChanging)Items).CollectionChanging += OnCollectionChanging;
		((INotifyCollectionChanged)Items).CollectionChanged += OnCollectionChanged;
		((INotifyPropertyChanged)Items).PropertyChanged += OnPropertyChanged;
	}

	public override string ToString()
	{
		return "{0}: Count={1}".FormatWithCurrentCulture(GetType().GetDisplayName(), Count);
	}

	private void OnCollectionChanging(object sender, NotifyCollectionChangingEventArgs e)
	{
		EventHandler<NotifyCollectionChangingEventArgs> collectionChanging = _collectionChanging;
		if (!object.ReferenceEquals(collectionChanging, null))
		{
			collectionChanging(this, e);
		}
	}

	private void OnCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		NotifyCollectionChangedEventHandler collectionChanged = _collectionChanged;
		if (!object.ReferenceEquals(collectionChanged, null))
		{
			collectionChanged(this, e);
		}
	}

	private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		PropertyChangedEventHandler propertyChanged = _propertyChanged;
		if (!object.ReferenceEquals(propertyChanged, null))
		{
			propertyChanged(this, e);
		}
	}
}
