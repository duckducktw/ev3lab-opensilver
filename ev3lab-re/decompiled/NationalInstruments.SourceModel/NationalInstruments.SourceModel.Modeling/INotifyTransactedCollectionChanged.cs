using System;

namespace NationalInstruments.SourceModel.Modeling;

public interface INotifyTransactedCollectionChanged
{
	event EventHandler<TransactedCollectionChangedEventArgs> TransactedCollectionChanged;
}
