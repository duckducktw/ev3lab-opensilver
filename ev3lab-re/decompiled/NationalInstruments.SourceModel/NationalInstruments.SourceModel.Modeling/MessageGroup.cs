using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "TODO")]
public class MessageGroup : IList<Message>, ICollection<Message>, IEnumerable<Message>, IEnumerable, INotifyCollectionChanged, IMessageCollectionOperations
{
	private List<MessageCollection> _collections;

	public Message this[int index]
	{
		get
		{
			MessageCollection collectionForIndex = GetCollectionForIndex(index);
			int offsetOfCollection = GetOffsetOfCollection(collectionForIndex);
			return collectionForIndex[index - offsetOfCollection];
		}
		set
		{
			throw new InvalidOperationException("Cannot set a collection group");
		}
	}

	public int Count => _collections.Sum((MessageCollection m) => m.Count);

	public bool IsReadOnly => true;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event NotifyCollectionChangedEventHandler CollectionChanged;

	public MessageGroup()
	{
		_collections = new List<MessageCollection>();
	}

	public void AddCollection(MessageCollection messages)
	{
		messages.CollectionChanged += MessagesCollectionChanged;
		_collections.Add(messages);
		if (CollectionChanged == null || messages.Count <= 0)
		{
			return;
		}
		int num = Count - messages.Count;
		foreach (Message message in messages)
		{
			CollectionChanged(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, message, num++));
		}
	}

	public void RemoveCollection(MessageCollection messages)
	{
		int offsetOfCollection = GetOffsetOfCollection(messages);
		if (!_collections.Remove(messages))
		{
			return;
		}
		messages.CollectionChanged -= MessagesCollectionChanged;
		if (CollectionChanged == null || messages.Count <= 0)
		{
			return;
		}
		foreach (Message message in messages)
		{
			CollectionChanged(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, message, offsetOfCollection++));
		}
	}

	public void ClearByCode(int code)
	{
		foreach (MessageCollection collection in _collections)
		{
			collection.ClearByCode(code);
		}
	}

	public void ClearByCategory(string category)
	{
		foreach (MessageCollection collection in _collections)
		{
			collection.ClearByCategory(category);
		}
	}

	public int IndexOf(Message item)
	{
		MessageCollection collectionFromMessage = GetCollectionFromMessage(item);
		if (collectionFromMessage != null)
		{
			int offsetOfCollection = GetOffsetOfCollection(collectionFromMessage);
			return offsetOfCollection + collectionFromMessage.IndexOf(item);
		}
		return -1;
	}

	public void Insert(int index, Message item)
	{
		throw new InvalidOperationException("Cannot insert into a collection group");
	}

	public void RemoveAt(int index)
	{
		throw new InvalidOperationException("Cannot remove from a collection group");
	}

	public void Add(Message item)
	{
		throw new InvalidOperationException("Cannot insert into a collection group");
	}

	public void Clear()
	{
		_collections.ForEach((MessageCollection m) =>
		{
			m.Clear();
		});
	}

	public bool Contains(Message item)
	{
		return _collections.Where((MessageCollection collection) => collection.Contains(item)).Any();
	}

	public void CopyTo(Message[] array, int arrayIndex)
	{
		throw new InvalidOperationException("Cannot copy a group");
	}

	public bool Remove(Message item)
	{
		throw new InvalidOperationException("Cannot remove a message from a group");
	}

	public IEnumerator<Message> GetEnumerator()
	{
		foreach (MessageCollection collection in _collections)
		{
			foreach (Message item in collection)
			{
				yield return item;
			}
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	private void MessagesCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (CollectionChanged == null)
		{
			return;
		}
		List<NotifyCollectionChangedEventArgs> list = ModifyEvent((MessageCollection)sender, e);
		foreach (NotifyCollectionChangedEventArgs item in list)
		{
			CollectionChanged(this, item);
		}
	}

	private MessageCollection GetCollectionForIndex(int index)
	{
		int num = 0;
		foreach (MessageCollection collection in _collections)
		{
			if (index >= num && index < num + collection.Count)
			{
				return collection;
			}
			num += collection.Count;
		}
		throw new ArgumentOutOfRangeException("index");
	}

	private int GetOffsetOfCollection(MessageCollection m)
	{
		int num = 0;
		foreach (MessageCollection collection in _collections)
		{
			if (object.ReferenceEquals(collection, m))
			{
				return num;
			}
			num += collection.Count;
		}
		return num;
	}

	private MessageCollection GetCollectionFromMessage(Message m)
	{
		return _collections.Where((MessageCollection collection) => collection.Contains(m)).FirstOrDefault();
	}

	private List<NotifyCollectionChangedEventArgs> ModifyEvent(MessageCollection collection, NotifyCollectionChangedEventArgs e)
	{
		List<NotifyCollectionChangedEventArgs> list = new List<NotifyCollectionChangedEventArgs>();
		int offsetOfCollection = GetOffsetOfCollection(collection);
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Add:
			foreach (object newItem in e.NewItems)
			{
				list.Add(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, newItem, offsetOfCollection++ + e.NewStartingIndex));
			}
			break;
		case NotifyCollectionChangedAction.Remove:
			foreach (object oldItem in e.OldItems)
			{
				list.Add(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, oldItem, offsetOfCollection++ + e.OldStartingIndex));
			}
			break;
		case NotifyCollectionChangedAction.Replace:
		{
			for (int i = 0; i < e.NewItems.Count; i++)
			{
				list.Add(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Replace, e.NewItems[i], e.OldItems[i], offsetOfCollection++ + e.NewStartingIndex));
			}
			break;
		}
		case NotifyCollectionChangedAction.Reset:
			list.Add(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
			break;
		}
		if (list.Count == 0)
		{
			return null;
		}
		return list;
	}
}
