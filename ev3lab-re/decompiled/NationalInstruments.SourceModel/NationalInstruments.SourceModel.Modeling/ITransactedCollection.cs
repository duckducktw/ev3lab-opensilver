using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;

namespace NationalInstruments.SourceModel.Modeling;

public interface ITransactedCollection<T> : ICollection<T>, IEnumerable<T>, IEnumerable
{
	void EnqueueCollectionChanged(TransactedEventManager eventManager, TransactionItem item, NotifyCollectionChangedEventArgs e);
}
