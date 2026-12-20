using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

public class TransactionEventArgs : EventArgs
{
	public TransactionScope Scope { get; private set; }

	public ITransactionInfo TransactionInfo { get; private set; }

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<TransactionItem> Transactions { get; private set; }

	public TransactionChangeReason Reason { get; private set; }

	public MessageCollection Messages { get; private set; }

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public TransactionEventArgs(TransactionScope scope, ITransactionInfo transactionInfo, List<TransactionItem> transactionItems, TransactionChangeReason reason, MessageCollection messages)
	{
		Scope = scope;
		TransactionInfo = transactionInfo;
		Transactions = transactionItems;
		Reason = reason;
		Messages = messages;
	}
}
