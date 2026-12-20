using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.PropertyEditing;

public abstract class PropertyValueCollection : IEnumerable<object>, IEnumerable, INotifyCollectionChanged
{
	private PropertyValue _parent;

	public PropertyValue Parent => _parent;

	public abstract object this[int index] { get; set; }

	public abstract int Count { get; }

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event NotifyCollectionChangedEventHandler CollectionChanged;

	protected PropertyValueCollection(PropertyValue parent)
	{
		_parent = parent;
	}

	public abstract void RemoveAt(int index);

	public abstract void Add(object item);

	public abstract IEnumerator<object> GetEnumerator();

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	protected void NotifyCollectionChanged(NotifyCollectionChangedEventArgs e)
	{
		CollectionChanged?.Invoke(this, e);
	}
}
