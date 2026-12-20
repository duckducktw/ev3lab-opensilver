using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.SourceModel.Modeling;

public class TransactedEventManager
{
	private List<TransactedEventInfo> _events = new List<TransactedEventInfo>();

	public void EnqueueEvent(TransactionItem item, EventArgs args, Action<EventArgs> action)
	{
		_events.Add(new TransactedEventInfo(item, args, action));
	}

	public void EnqueueFilteredEvent(TransactionItem item, EventArgs args, Action<EventArgs> action, ITransactedCollectionEventFilter filter)
	{
		_events.Add(new TransactedEventInfo(item, args, action, filter));
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1030:UseEventsWhereAppropriate", Justification = "TODO")]
	public List<Message> FireEvents()
	{
		List<Message> list = new List<Message>();
		IEnumerable<IGrouping<ITransactedCollectionEventFilter, TransactedEventInfo>> enumerable = from p in _events
			group p by p.Filter;
		foreach (IGrouping<ITransactedCollectionEventFilter, TransactedEventInfo> item in enumerable)
		{
			if (item.Key != null)
			{
				item.Key.BeginFilter(item.ToList());
			}
		}
		foreach (TransactedEventInfo @event in _events)
		{
			Message message = @event.Fire();
			if (message != null)
			{
				list.Add(message);
			}
		}
		foreach (IGrouping<ITransactedCollectionEventFilter, TransactedEventInfo> item2 in enumerable)
		{
			if (item2.Key != null)
			{
				item2.Key.EndFilter();
			}
		}
		return list;
	}
}
