namespace NationalInstruments.SourceModel.Modeling;

public static class PropertyTransactionRecruiterExtensions
{
	public static void EnlistPropertyItem<T>(this ITransactionRecruiter recruiter, Element targetElement, string propertyName, T oldValue, T newValue, PropertySetter<T> setter, TransactionHints indicator)
	{
		TypedPropertyTransactionItem<T> typedPropertyTransactionItem = new TypedPropertyTransactionItem<T>(targetElement, propertyName, oldValue, newValue, setter);
		typedPropertyTransactionItem.Hints = indicator;
		recruiter.RecordTransaction(typedPropertyTransactionItem);
	}
}
