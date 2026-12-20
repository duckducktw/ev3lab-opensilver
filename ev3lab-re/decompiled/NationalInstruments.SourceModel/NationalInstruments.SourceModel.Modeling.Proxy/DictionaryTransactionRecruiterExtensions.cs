using System.Collections;
using System.Collections.Generic;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

public static class DictionaryTransactionRecruiterExtensions
{
	public static void EnlistDictionaryItem(this ITransactionRecruiter recruiter, Element targetElement, IDictionary transactedDictionary, DictionaryChangeTypes changeType, object oldValue, object newValue, object key, TransactionHints hints)
	{
		DictionaryTransactionItem dictionaryTransactionItem = new DictionaryTransactionItem(targetElement, transactedDictionary, oldValue, newValue, key, changeType);
		dictionaryTransactionItem.Hints = hints;
		DictionaryTransactionItem item = dictionaryTransactionItem;
		recruiter.RecordTransaction(item);
	}

	public static void EnlistDictionaryItem<TKey, TValue>(this ITransactionRecruiter recruiter, Element targetElement, IDictionary<TKey, TValue> transactedDictionary, DictionaryChangeTypes changeType, TValue oldValue, TValue newValue, TKey key, TransactionHints hints)
	{
		GenericDictionaryTransactionItem<TKey, TValue> genericDictionaryTransactionItem = new GenericDictionaryTransactionItem<TKey, TValue>(targetElement, transactedDictionary, oldValue, newValue, key, changeType);
		genericDictionaryTransactionItem.Hints = hints;
		GenericDictionaryTransactionItem<TKey, TValue> item = genericDictionaryTransactionItem;
		recruiter.RecordTransaction(item);
	}
}
