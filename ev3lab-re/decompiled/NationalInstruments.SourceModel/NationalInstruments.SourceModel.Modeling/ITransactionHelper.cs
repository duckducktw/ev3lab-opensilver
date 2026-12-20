using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

public interface ITransactionHelper
{
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	TransactionResultStatus GetEffectiveResult(List<TransactionResultStatus> results);

	bool IsDescendantOfTargetElementChanged(Element targetElement, TransactionItem transactionItem);

	bool IsAncestorOfTargetElementChanged(Element targetElement, TransactionItem transactionItem);

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	Dictionary<ParentChildTransactionItem, ParentChildTransactionItem> GetMoveTransactions(List<TransactionItem> transactions, Type childElementBaseType);
}
