using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

public interface ITransactionEvaluator
{
	void TransactionItemAdded(TransactionItem itemAdded, TransactionContext context);

	void EvaluateTransaction(Transaction transaction, TransactionContext context, bool runRules);

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	bool ValidateObjectsInTransaction(List<ValidationContext> contexts, Transaction transaction, ValidationState validationTime);

	void CommitSucceeded(Transaction transaction);

	void TransitionRemovedElementsToEndState(Transaction transaction);

	bool AreRulesRunning();
}
