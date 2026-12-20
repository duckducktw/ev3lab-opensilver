using NationalInstruments;

namespace System.Collections.Specialized;

public class CollectionChangedEventManager : WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>
{
	protected override void StartListening(object source)
	{
		if (source is INotifyCollectionChanged notifyCollectionChanged)
		{
			notifyCollectionChanged.CollectionChanged += DeliverEvent;
		}
	}

	protected override void StopListening(object source)
	{
		if (source is INotifyCollectionChanged notifyCollectionChanged)
		{
			notifyCollectionChanged.CollectionChanged -= DeliverEvent;
		}
	}
}
