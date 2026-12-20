using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class EmbeddedQualifiedScopeUnresolve : EmbeddedQualifiedScopeWork
{
	private DependencyUnresolveReason _reason;

	public EmbeddedQualifiedScopeUnresolve(EmbeddedQualifiedScopeBase scope, TransactedObject<IQualifiedObject> target, TransactedObject<IQualifiedDependency> source, DependencyUnresolveReason reason)
		: base(scope, target, source)
	{
		_reason = reason;
	}

	public override void ExecuteWorkInTransaction()
	{
		_source.Object.EvaluateUnresolve(_target.Object, _reason);
		_scope.CompleteTransactedUnresolve(_source, _target, _reason);
	}

	public override void ManagePostTransactionDelegate()
	{
		_source.TransactionManager.RemovePostTransactionDelegate(_source.Object.Dependent, _source.Object.EnsureStateFromQualifiedObjects);
	}
}
