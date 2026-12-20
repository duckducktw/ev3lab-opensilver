using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

public class TransactedEventInfo
{
	public bool Ignore { get; set; }

	public bool Skip { get; set; }

	public EventArgs Arguments { get; set; }

	private Action<EventArgs> Action { get; set; }

	public ITransactedCollectionEventFilter Filter { get; private set; }

	public TransactionItem TransactionItem { get; private set; }

	public TransactedEventInfo(TransactionItem item, EventArgs args, Action<EventArgs> action)
	{
		TransactionItem = item;
		Arguments = args;
		Action = action;
		Ignore = false;
	}

	public TransactedEventInfo(TransactionItem item, EventArgs args, Action<EventArgs> action, ITransactedCollectionEventFilter filter)
	{
		TransactionItem = item;
		Arguments = args;
		Action = action;
		Ignore = false;
		Filter = filter;
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Weneedtobothcatchanyexceptionthrownbynotificationhandlershereandaccesstheexceptionobjecttogetitsmessage")]
	[SuppressMessage("Microsoft.Design", "CA1030:UseEventsWhereAppropriate", Justification = "TODO")]
	public Message Fire()
	{
		if (Filter != null)
		{
			Filter.FilterEvent(this);
		}
		if (!Ignore && !Skip)
		{
			Action(Arguments);
			return null;
		}
		return null;
	}
}
