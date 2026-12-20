using System.Collections;
using System.Collections.Generic;

namespace NationalInstruments.SourceModel.Modeling;

public static class ListTransactionRecruiterExtensions
{
	public static void EnlistListItem<T>(this ITransactionRecruiter recruiter, Element targetElement, IList<T> transactedList, ListChangeTypes changeType, T oldValue, T newValue, int index, TransactionHints hints)
	{
		GenericListTransactionItem<T> genericListTransactionItem = new GenericListTransactionItem<T>(targetElement, transactedList, changeType, oldValue, newValue, index);
		genericListTransactionItem.Hints = hints;
		recruiter.RecordTransaction(genericListTransactionItem);
	}

	public static void EnlistListItem(this ITransactionRecruiter recruiter, Element targetElement, IList transactedList, ListChangeTypes changeType, object oldValue, object newValue, int index, TransactionHints hints)
	{
		ListTransactionItem listTransactionItem = new ListTransactionItem(targetElement, transactedList, changeType, oldValue, newValue, index);
		listTransactionItem.Hints = hints;
		recruiter.RecordTransaction(listTransactionItem);
	}
}
