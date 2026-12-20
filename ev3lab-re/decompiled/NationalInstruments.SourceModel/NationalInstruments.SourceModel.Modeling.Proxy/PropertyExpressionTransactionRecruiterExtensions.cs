namespace NationalInstruments.SourceModel.Modeling.Proxy;

public static class PropertyExpressionTransactionRecruiterExtensions
{
	public static void EnlistPropertyExpressionSetItem(this ITransactionRecruiter recruiter, XamlElement targetElement, PropertyIdentifier property, PropertyExpression oldExpression, PropertyExpression newExpression, TransactionHints hints)
	{
		PropertyExpressionSetTransactionItem propertyExpressionSetTransactionItem = new PropertyExpressionSetTransactionItem(targetElement, property, oldExpression, newExpression);
		propertyExpressionSetTransactionItem.Hints = hints;
		recruiter.RecordTransaction(propertyExpressionSetTransactionItem);
	}

	public static void EnlistPropertyExpressionReplaceValueItem(this ITransactionRecruiter recruiter, XamlElement targetElement, PropertyIdentifier property, object oldValue, object newValue, TransactionHints hints)
	{
		PropertyExpressionReplaceValueTransactionItem propertyExpressionReplaceValueTransactionItem = new PropertyExpressionReplaceValueTransactionItem(targetElement, property, oldValue, newValue);
		propertyExpressionReplaceValueTransactionItem.Hints = hints;
		recruiter.RecordTransaction(propertyExpressionReplaceValueTransactionItem);
	}
}
