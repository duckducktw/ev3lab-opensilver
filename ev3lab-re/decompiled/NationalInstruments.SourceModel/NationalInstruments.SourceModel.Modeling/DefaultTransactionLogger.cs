using System;
using System.ComponentModel.Composition;

namespace NationalInstruments.SourceModel.Modeling;

[Export(typeof(ITransactionLogger))]
public class DefaultTransactionLogger : ITransactionLogger
{
	public void LogBeginTransaction(TransactionScope transactionLevel, string description, TransactionPurpose transactionType)
	{
	}

	public void LogTransactionItem(TransactionItem item)
	{
	}

	public void LogBeginPreValidation()
	{
	}

	public void LogEndPreValidation(bool result, string errorMessage)
	{
	}

	public void LogBeginRules()
	{
	}

	public void LogRanRule(Type ruleClass, TransactionResultStatus result, long timeElapsed)
	{
	}

	public void LogEndRules()
	{
	}

	public void LogBeginPostValidation()
	{
	}

	public void LogEndPostValidation(bool result, string errorMessage)
	{
	}

	public void LogEndTransaction(TransactionChangeReason result)
	{
	}
}
