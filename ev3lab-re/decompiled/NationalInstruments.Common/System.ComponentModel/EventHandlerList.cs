namespace System.ComponentModel;

public sealed class EventHandlerList : IDisposable
{
	private sealed class ListEntry
	{
		internal Delegate handler;

		internal object key;

		internal ListEntry next;

		public ListEntry(object key, Delegate handler, ListEntry next)
		{
			this.next = next;
			this.key = key;
			this.handler = handler;
		}
	}

	private ListEntry head;

	public Delegate this[object key]
	{
		get
		{
			return Find(key)?.handler;
		}
		set
		{
			ListEntry listEntry = Find(key);
			if (listEntry != null)
			{
				listEntry.handler = value;
			}
			else
			{
				head = new ListEntry(key, value, head);
			}
		}
	}

	public void AddHandler(object key, Delegate value)
	{
		ListEntry listEntry = Find(key);
		if (listEntry != null)
		{
			listEntry.handler = Delegate.Combine(listEntry.handler, value);
		}
		else
		{
			head = new ListEntry(key, value, head);
		}
	}

	public void Dispose()
	{
		head = null;
	}

	public void RemoveHandler(object key, Delegate value)
	{
		ListEntry listEntry = Find(key);
		if (listEntry != null)
		{
			listEntry.handler = Delegate.Remove(listEntry.handler, value);
		}
	}

	private ListEntry Find(object key)
	{
		ListEntry next;
		for (next = head; next != null; next = next.next)
		{
			if (next.key == key)
			{
				return next;
			}
		}
		return next;
	}
}
