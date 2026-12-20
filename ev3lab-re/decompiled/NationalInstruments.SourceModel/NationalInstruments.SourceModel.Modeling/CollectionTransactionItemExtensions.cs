using System.Collections.Generic;

namespace NationalInstruments.SourceModel.Modeling;

public static class CollectionTransactionItemExtensions
{
	public static void EnlistCollectionItem<T>(this ITransactionRecruiter recruiter, Element targetElement, ICollection<T> transactedCollection, CollectionChangeTypes changeType, T item, TransactionHints hints)
	{
		GenericCollectionTransactionItem<T> genericCollectionTransactionItem = new GenericCollectionTransactionItem<T>(targetElement, transactedCollection, changeType, item);
		genericCollectionTransactionItem.Hints = hints;
		recruiter.RecordTransaction(genericCollectionTransactionItem);
	}
}
