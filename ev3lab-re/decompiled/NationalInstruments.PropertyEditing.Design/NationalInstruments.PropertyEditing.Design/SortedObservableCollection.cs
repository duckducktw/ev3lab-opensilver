using System;
using System.Collections.Generic;

namespace NationalInstruments.PropertyEditing.Design;

public class SortedObservableCollection<T> : SortedObservableCollectionBase<T, T>
{
	public SortedObservableCollection(IComparer<T> comparer)
		: base((Func<T, T>)((T t) => t), comparer)
	{
	}

	public SortedObservableCollection()
		: base((Func<T, T>)((T t) => t), (IComparer<T>)Comparer<T>.Default)
	{
	}
}
