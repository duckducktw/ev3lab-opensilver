using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class EmbeddedQualifiedScopeNameChange : EmbeddedQualifiedScopeWork
{
	private QualifiedName _oldTargetName;

	public EmbeddedQualifiedScopeNameChange(EmbeddedQualifiedScopeBase scope, TransactedObject<IQualifiedObject> target, TransactedObject<IQualifiedDependency> source, QualifiedName oldTargetName)
		: base(scope, target, source)
	{
		_oldTargetName = oldTargetName;
	}

	public override void ExecuteWorkInTransaction()
	{
		if (_source.Object.ParentScope != null)
		{
			if (_source.Object.EvaluateNameChange(_target.Object) == DependencyResolutionResult.DependencyNotResolved)
			{
				_scope.CompleteTransactedUnresolve(_source, _target, DependencyUnresolveReason.Renamed);
				return;
			}
			_scope.CompleteTransactedNameChange(_source, _target, _oldTargetName);
			_source.TransactionManager.DefaultDirtyState = true;
		}
	}

	public override void ManagePostTransactionDelegate()
	{
		_source.TransactionManager.AttachPostTransactionDelegate(_source.Object.Dependent, _source.Object.EnsureStateFromQualifiedObjects);
	}
}
