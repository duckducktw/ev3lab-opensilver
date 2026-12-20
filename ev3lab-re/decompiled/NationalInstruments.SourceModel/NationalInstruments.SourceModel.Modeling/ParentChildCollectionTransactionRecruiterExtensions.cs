namespace NationalInstruments.SourceModel.Modeling;

public static class ParentChildCollectionTransactionRecruiterExtensions
{
	public static void EnlistParentChildItem(this ITransactionRecruiter recruiter, Element targetElement, Element oldParent, int oldParentIndex, Element newParent, int newParentIndex, InsertChild oldInserter, InsertChild newInserter, RemoveChild oldRemover, RemoveChild newRemover, TransactionHints hints)
	{
		ParentChildTransactionItem parentChildTransactionItem = new ParentChildTransactionItem(targetElement, oldParent, oldParentIndex, newParent, newParentIndex, oldInserter, newInserter, oldRemover, newRemover);
		parentChildTransactionItem.Hints = hints;
		recruiter.RecordTransaction(parentChildTransactionItem);
	}

	public static void EnlistParentChildAliasItem<T>(this ITransactionRecruiter recruiter, T aliasedChild, int aliasIndex, ITransactedCollection<T> collection, InsertChildAlias<T> insertAlias, RemoveChildAlias<T> removeAlias, AliasTransactionType action, TransactionHints hints) where T : Element
	{
		ParentChildAliasTransactionItem<T> parentChildAliasTransactionItem = new ParentChildAliasTransactionItem<T>(aliasedChild, aliasIndex, collection, insertAlias, removeAlias, action);
		parentChildAliasTransactionItem.Hints = hints;
		recruiter.RecordTransaction(parentChildAliasTransactionItem);
	}
}
