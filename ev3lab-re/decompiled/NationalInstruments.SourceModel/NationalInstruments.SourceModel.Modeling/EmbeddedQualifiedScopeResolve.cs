using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class EmbeddedQualifiedScopeResolve : EmbeddedQualifiedScopeWork
{
	private bool _resolveShouldManagePostTransactionDelegate;

	public EmbeddedQualifiedScopeResolve(EmbeddedQualifiedScopeBase scope, TransactedObject<IQualifiedObject> target, TransactedObject<IQualifiedDependency> source, bool resolveShouldManagePostTransactionDelegate)
		: base(scope, target, source)
	{
		_resolveShouldManagePostTransactionDelegate = resolveShouldManagePostTransactionDelegate;
	}

	public override void ExecuteWorkInTransaction()
	{
		DependencyResolutionResult dependencyResolutionResult = _source.Object.EvaluateResolve(_target.Object);
		if (dependencyResolutionResult == DependencyResolutionResult.ObjectResolvesDependency)
		{
			_scope.CompleteTransactedResolve(_source, _target);
		}
	}

	public override void ManagePostTransactionDelegate()
	{
		if (_resolveShouldManagePostTransactionDelegate)
		{
			_source.TransactionManager.AttachPostTransactionDelegate(_source.Object.Dependent, _source.Object.EnsureStateFromQualifiedObjects);
		}
	}
}
