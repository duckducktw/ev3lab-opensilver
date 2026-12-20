namespace NationalInstruments.SourceModel.Modeling.Proxy;

public static class DictionaryModelElementTransactionRecruiterExtensions
{
	public static void EnlistDictionaryModelElementItem(this ITransactionRecruiter recruiter, DictionaryModelElement dictionaryProxy, DictionaryChangeTypes changeType, XamlElement oldProxy, XamlElement newProxy, object key, TransactionHints indicator)
	{
		DictionaryModelElementTransactionItem dictionaryModelElementTransactionItem = new DictionaryModelElementTransactionItem(dictionaryProxy, changeType, oldProxy, newProxy, key);
		dictionaryModelElementTransactionItem.Hints = indicator;
		recruiter.RecordTransaction(dictionaryModelElementTransactionItem);
	}
}
