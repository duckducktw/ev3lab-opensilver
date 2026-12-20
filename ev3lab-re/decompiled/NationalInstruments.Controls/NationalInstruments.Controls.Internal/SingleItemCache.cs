using System;
using System.Collections.Generic;

namespace NationalInstruments.Controls.Internal;

internal sealed class SingleItemCache<TSource, TItem> where TItem : class
{
	private readonly Func<TSource, TItem> _createItem;

	private TSource _lastSource;

	private TItem _item;

	public SingleItemCache(Func<TSource, TItem> createItem)
	{
		_createItem = createItem;
	}

	public TItem GetItem(TSource source)
	{
		bool flag = EqualityComparer<TSource>.Default.Equals(source, _lastSource);
		if (object.ReferenceEquals(_item, null) || !flag)
		{
			_lastSource = source;
			_item = _createItem(_lastSource);
		}
		return _item;
	}
}
