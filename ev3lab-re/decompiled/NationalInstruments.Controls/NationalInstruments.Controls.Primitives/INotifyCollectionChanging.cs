using System;

namespace NationalInstruments.Controls.Primitives;

public interface INotifyCollectionChanging
{
	event EventHandler<NotifyCollectionChangingEventArgs> CollectionChanging;
}
