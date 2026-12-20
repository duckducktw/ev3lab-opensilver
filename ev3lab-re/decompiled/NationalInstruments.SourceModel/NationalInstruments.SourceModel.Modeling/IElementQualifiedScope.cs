using System;
using System.Collections.Generic;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Modeling;

public interface IElementQualifiedScope : IQualifiedScope, IQualifiedObject
{
	IEnumerable<IQualifiedObject> AllQualifiedObjects { get; }

	IEnumerable<IQualifiedDependency> AllQualifiedDependencies { get; }

	IEnumerable<QualifiedRelationship> AllRelationships { get; }

	event EventHandler<DependencyChangedEventArgs> DependencyChanged;

	void AddQualifiedObject(IQualifiedObject target);

	void RemoveQualifiedObject(IQualifiedObject target);

	void AddQualifiedDependent(IQualifiedDependent source);

	void RemoveQualifiedDependent(IQualifiedDependent source);

	void DetachParentScope();

	void AttachParentScope(IElementQualifiedScope parentScope);

	void ExtractChildScope(IElementQualifiedScope childScope);

	void MergeChildScope(IElementQualifiedScope childScope);

	void UpdateQualifiedObjectName(IQualifiedObject target, QualifiedName oldName);

	void UpdateQualifiedDependencyTargetName(IQualifiedDependency dependency, QualifiedName oldTargetName, bool resolveShouldManagePostTransactionDelegate);

	void NotifyDependencyChanged(DependencyChangedEventArgs e);
}
