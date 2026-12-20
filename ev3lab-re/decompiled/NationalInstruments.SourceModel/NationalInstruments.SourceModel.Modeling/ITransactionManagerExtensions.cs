namespace NationalInstruments.SourceModel.Modeling;

public static class ITransactionManagerExtensions
{
	public static IActiveTransaction CheckNullBeginTransaction(this ITransactionManager transactionManager, string description, TransactionPurpose transactionType)
	{
		return transactionManager?.BeginTransaction(description, transactionType);
	}

	public static void CheckNullCommit(this IActiveTransaction transaction)
	{
		transaction?.Commit();
	}
}
