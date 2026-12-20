using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;

namespace NationalInstruments.SourceModel.Modeling;

public interface IParentChildCollection<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, INotifyCollectionChanged
{
	bool IsAlias(T item);

	bool IsChild(T item);

	void AddAlias(T item);

	void RemoveAlias(T item);
}
