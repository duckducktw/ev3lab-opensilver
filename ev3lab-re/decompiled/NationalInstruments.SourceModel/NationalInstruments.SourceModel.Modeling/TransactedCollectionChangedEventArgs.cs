using System;
using System.Collections.Specialized;

namespace NationalInstruments.SourceModel.Modeling;

public sealed class TransactedCollectionChangedEventArgs : EventArgs
{
	public TransactedEventManager EventManager { get; private set; }

	public TransactionItem TransactionItem { get; private set; }

	public NotifyCollectionChangedEventArgs EventArgs { get; private set; }

	public TransactedCollectionChangedEventArgs(TransactedEventManager eventManager, TransactionItem item, NotifyCollectionChangedEventArgs eventArgs)
	{
		EventManager = eventManager;
		TransactionItem = item;
		EventArgs = eventArgs;
	}
}
