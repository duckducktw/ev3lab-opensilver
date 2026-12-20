namespace NationalInstruments.SourceModel.Modeling.Proxy;

public static class ListModelElementTransactionRecruiterExtensions
{
	public static void EnlistListModelElementItem(this ITransactionRecruiter recruiter, ListModelElement listProxy, ListChangeTypes changeType, XamlElement oldProxy, XamlElement newProxy, int index, TransactionHints hints)
	{
		ListModelElementTransactionItem listModelElementTransactionItem = new ListModelElementTransactionItem(listProxy, changeType, oldProxy, newProxy, index);
		listModelElementTransactionItem.Hints = hints;
		recruiter.RecordTransaction(listModelElementTransactionItem);
	}
}
