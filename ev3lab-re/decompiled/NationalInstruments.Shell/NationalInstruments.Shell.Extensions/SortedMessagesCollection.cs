using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.Shell.Extensions;

public class SortedMessagesCollection : ObservableCollection<Message>
{
	private MessageGroup _allMessages;

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	public MessageGroup AllMessages
	{
		get
		{
			return _allMessages;
		}
		set
		{
			if (_allMessages != null)
			{
				_allMessages.CollectionChanged -= OnCollectionChanged;
			}
			_allMessages = value;
			Clear();
			if (_allMessages != null)
			{
				_allMessages.CollectionChanged += OnCollectionChanged;
				Message[] array = new Message[_allMessages.Count];
				for (int i = 0; i < _allMessages.Count; i++)
				{
					array[i] = _allMessages[i];
				}
				Array.Sort(array, (Message x, Message y) => y.Severity.CompareTo(x.Severity));
				this.AddRange(array);
			}
		}
	}

	private void OnCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.OldItems != null)
		{
			foreach (Message oldItem in e.OldItems)
			{
				Remove(oldItem);
			}
		}
		if (e.NewItems == null)
		{
			return;
		}
		foreach (Message newItem in e.NewItems)
		{
			InsertMessageSorted(newItem);
		}
	}

	private void InsertMessageSorted(Message newMessage)
	{
		int num = 0;
		int num2 = Count;
		while (num < num2)
		{
			int num3 = (num + num2) / 2;
			if (newMessage.Severity.CompareTo(base[num3].Severity) < 0)
			{
				num = num3 + 1;
			}
			else
			{
				num2 = num3;
			}
		}
		int index = num2;
		base.InsertItem(index, newMessage);
	}
}
