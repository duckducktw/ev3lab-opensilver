namespace NationalInstruments.SourceModel.Modeling;

public static class TransactionRecruiterHelpers
{
	public static void EnlistPropertyChanged<TTarget>(this ITransactionRecruiter recruiter, TTarget target, string propertyName) where TTarget : Element
	{
		recruiter.EnlistPropertyItem(target, propertyName, 1, 1, (int v, TransactionItemCallbackReason r) =>
		{
		}, TransactionHints.None);
	}
}
