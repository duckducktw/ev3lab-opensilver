using System.Collections;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Controls.Primitives;

namespace NationalInstruments.Controls.Internal;

[SuppressMessage("Microsoft.Naming", "CA1711:IdentifiersShouldNotHaveIncorrectSuffix", Justification = "Matches WPF type definition.")]
[SuppressMessage("Microsoft.Design", "CA1010:CollectionsShouldImplementGenericInterface", Justification = "Matches WPF type definition.")]
internal sealed class CompositeCollection : ICollectionViewFactory, IEnumerable
{
	private ObservableCollection<object> _collection = new ObservableCollection<object>();

	public int Count => _collection.Count;

	public object this[int index]
	{
		get
		{
			return _collection[index];
		}
		set
		{
			_collection[index] = value;
		}
	}

	ICollectionView ICollectionViewFactory.CreateView()
	{
		return new ObservableCollectionView(_collection);
	}

	public void Add(object item)
	{
		_collection.Add(item);
	}

	public void Clear()
	{
		while (_collection.Count > 0)
		{
			_collection.RemoveAt(_collection.Count - 1);
		}
	}

	public void Insert(int index, object item)
	{
		_collection.Insert(index, item);
	}

	public void Remove(object item)
	{
		_collection.Remove(item);
	}

	public void RemoveAt(int index)
	{
		_collection.RemoveAt(index);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return _collection.GetEnumerator();
	}
}
