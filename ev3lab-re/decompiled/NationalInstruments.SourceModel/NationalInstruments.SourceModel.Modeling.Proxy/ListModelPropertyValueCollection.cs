using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

public class ListModelPropertyValueCollection : PropertyValueCollection
{
	private ReadOnlyListModelPropertyValue _parentValue;

	public override object this[int index]
	{
		get
		{
			return _parentValue.Values[index];
		}
		set
		{
			_parentValue.ReplaceElement(value, index);
		}
	}

	public override int Count => _parentValue.Values.Count;

	public ListModelPropertyValueCollection(ReadOnlyListModelPropertyValue value)
		: base(value)
	{
		_parentValue = value;
	}

	public override void RemoveAt(int index)
	{
		_parentValue.RemoveAt(index);
	}

	public override void Add(object item)
	{
		_parentValue.AddElement(item);
	}

	public override IEnumerator<object> GetEnumerator()
	{
		return _parentValue.Values.Cast<object>().GetEnumerator();
	}

	internal void ForwardCollectionChange(NotifyCollectionChangedEventArgs e)
	{
		NotifyCollectionChanged(e);
	}
}
