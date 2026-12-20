using System;

namespace NationalInstruments.SourceModel.Modeling;

public interface ITransactionLogger
{
	void LogBeginTransaction(TransactionScope transactionLevel, string description, TransactionPurpose transactionType);

	void LogTransactionItem(TransactionItem item);

	void LogBeginPreValidation();

	void LogEndPreValidation(bool result, string errorMessage);

	void LogBeginRules();

	void LogRanRule(Type ruleClass, TransactionResultStatus result, long timeElapsed);

	void LogEndRules();

	void LogBeginPostValidation();

	void LogEndPostValidation(bool result, string errorMessage);

	void LogEndTransaction(TransactionChangeReason result);
}
