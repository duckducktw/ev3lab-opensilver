using System;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.SourceModel.Modeling;

public sealed class TransactionPropertyEditContext : IPropertyEditContext, IDisposable
{
	private enum EditContextState
	{
		NotStarted,
		Open,
		Closed
	}

	private ITransactionManager _transactionManager;

	private IActiveTransaction _transaction;

	private ICompletedTransaction _completedTransaction;

	private EditContextState _transactionState;

	public TransactionPropertyEditContext(ITransactionManager manager)
	{
		manager.VerifyArgumentIsNotNull("manager");
		_transactionManager = manager;
		_transactionState = EditContextState.NotStarted;
	}

	public void BeginEdit()
	{
		if (_transactionState != EditContextState.NotStarted)
		{
			throw new InvalidOperationException("cannot begin edit twice");
		}
		_transaction = _transactionManager.BeginTransaction("property edit", TransactionPurpose.User);
		_transactionState = EditContextState.Open;
	}

	public bool CanBatch(IPropertyEdit edit)
	{
		if (!(edit is Element element))
		{
			return false;
		}
		return object.ReferenceEquals(element.TransactionManager, _transactionManager);
	}

	public void Commit()
	{
		if (_transactionState == EditContextState.Open)
		{
			_completedTransaction = _transaction.Commit();
			_transactionState = EditContextState.Closed;
		}
	}

	public void Cancel()
	{
		if (_transactionState == EditContextState.Open)
		{
			_transaction.Cancel();
			_transactionState = EditContextState.Closed;
		}
	}

	public void Rollback()
	{
		if (_transactionState == EditContextState.Open)
		{
			Cancel();
		}
		else if (_completedTransaction != null)
		{
			_transactionManager.RollbackThroughTransaction(_completedTransaction);
		}
		_completedTransaction = null;
		_transaction = null;
	}

	public void Dispose()
	{
		if (_transaction != null)
		{
			_transaction.Dispose();
			_transaction = null;
		}
		GC.SuppressFinalize(this);
	}
}
