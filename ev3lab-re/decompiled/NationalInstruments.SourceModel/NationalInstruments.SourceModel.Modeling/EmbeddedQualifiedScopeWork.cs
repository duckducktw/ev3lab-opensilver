using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal abstract class EmbeddedQualifiedScopeWork : IQueuedTransactedWork
{
	protected EmbeddedQualifiedScopeBase _scope;

	protected TransactedObject<IQualifiedObject> _target;

	protected TransactedObject<IQualifiedDependency> _source;

	public IEnumerable<ITransactionManager> TransactionManagers
	{
		get
		{
			if (_source.TransactionManager != null)
			{
				yield return _source.TransactionManager;
			}
			if (_target.TransactionManager != null)
			{
				yield return _target.TransactionManager;
			}
		}
	}

	public bool CanTransact => _source.TransactionManager != null;

	public bool IsSpanning => _source.TransactionManager != _target.TransactionManager;

	public EmbeddedQualifiedScopeWork(EmbeddedQualifiedScopeBase scope, TransactedObject<IQualifiedObject> target, TransactedObject<IQualifiedDependency> source)
	{
		_scope = scope;
		_target = target;
		_source = source;
	}

	public void ExecuteWork()
	{
		if (_source.TransactionManager != null)
		{
			ITransactionManager transactionManager = _source.TransactionManager;
			ITransactionManager transactionManager2 = _target.TransactionManager;
			if (transactionManager2 == transactionManager)
			{
				transactionManager2 = null;
			}
			BeginTransactionState beginTransactionState = transactionManager.ShouldBeginTransaction();
			BeginTransactionState beginTransactionState2 = BeginTransactionState.AddItemsDirectly;
			if (transactionManager2 != null)
			{
				beginTransactionState2 = transactionManager2.ShouldBeginTransaction();
			}
			if ((beginTransactionState == BeginTransactionState.ShouldBeginTransaction || beginTransactionState == BeginTransactionState.AddItemsDirectly) && (beginTransactionState2 == BeginTransactionState.ShouldBeginTransaction || beginTransactionState2 == BeginTransactionState.AddItemsDirectly))
			{
				IActiveTransaction activeTransaction = null;
				IActiveTransaction activeTransaction2 = null;
				if (beginTransactionState == BeginTransactionState.ShouldBeginTransaction)
				{
					activeTransaction = transactionManager.BeginTransaction("DependencyResolutionDependent", TransactionPurpose.NonUser);
				}
				if (beginTransactionState2 == BeginTransactionState.ShouldBeginTransaction)
				{
					activeTransaction2 = transactionManager2.BeginTransaction("DependencyResolutionResolver", TransactionPurpose.NonUser);
				}
				try
				{
					ExecuteWorkInTransaction();
					if (IsSpanning)
					{
						ManagePostTransactionDelegate();
					}
					activeTransaction?.Commit();
					activeTransaction2?.Commit();
					return;
				}
				catch
				{
					activeTransaction?.Cancel();
					activeTransaction2?.Cancel();
					throw;
				}
			}
			if (beginTransactionState2 == BeginTransactionState.CannotBeginOne)
			{
				transactionManager2.QueueWork(this);
			}
			else
			{
				transactionManager.QueueWork(this);
			}
		}
		else
		{
			ExecuteWorkInTransaction();
		}
	}

	public abstract void ManagePostTransactionDelegate();

	public abstract void ExecuteWorkInTransaction();
}
