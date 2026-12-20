using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class EmptyParentChildrenCollection : IParentChildCollection<Element>, IList<Element>, ICollection<Element>, IEnumerable<Element>, IEnumerable, INotifyCollectionChanged
{
	private IEnumerable<Element> _enumerable;

	public Element this[int index]
	{
		get
		{
			throw new ArgumentOutOfRangeException("index");
		}
		set
		{
			throw new ArgumentOutOfRangeException("index");
		}
	}

	public int Count => 0;

	public bool IsReadOnly => true;

	public event NotifyCollectionChangedEventHandler CollectionChanged;

	public EmptyParentChildrenCollection()
	{
		_enumerable = Enumerable.Empty<Element>();
	}

	public void InvokeCollectionChanged(NotifyCollectionChangedEventArgs e)
	{
		CollectionChanged?.Invoke(this, e);
	}

	public bool IsAlias(Element item)
	{
		return false;
	}

	public bool IsChild(Element item)
	{
		return false;
	}

	public void AddAlias(Element item)
	{
		throw new NotImplementedException();
	}

	public void RemoveAlias(Element item)
	{
		throw new NotImplementedException();
	}

	public int IndexOf(Element item)
	{
		return -1;
	}

	public void Insert(int index, Element item)
	{
		throw new ArgumentOutOfRangeException("index");
	}

	public void RemoveAt(int index)
	{
		throw new ArgumentOutOfRangeException("index");
	}

	public void Add(Element item)
	{
		throw new NotImplementedException();
	}

	public void Clear()
	{
	}

	public bool Contains(Element item)
	{
		return false;
	}

	public void CopyTo(Element[] array, int arrayIndex)
	{
	}

	public bool Remove(Element item)
	{
		return false;
	}

	public IEnumerator<Element> GetEnumerator()
	{
		return _enumerable.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return _enumerable.GetEnumerator();
	}
}
