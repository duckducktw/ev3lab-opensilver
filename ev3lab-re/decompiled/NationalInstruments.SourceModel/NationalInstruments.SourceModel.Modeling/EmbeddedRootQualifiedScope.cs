using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class EmbeddedRootQualifiedScope : EmbeddedQualifiedScopeBase
{
	public override IEnumerable<IQualifiedObject> AllQualifiedObjects => Targets;

	public override IEnumerable<IQualifiedDependency> AllQualifiedDependencies => Sources;

	public EmbeddedRootQualifiedScope(Element outerElement)
		: base(outerElement)
	{
	}

	public override IEnumerable<IQualifiedObject> Resolve(QualifiedName scopeName, QualifiedName qualifiedName)
	{
		return ResolveWithCachedTargets(scopeName, qualifiedName);
	}

	public override void AddQualifiedObject(IQualifiedObject target)
	{
		CacheTarget(target);
		ResolveAddedQualifiedObject(target);
	}

	public override void RemoveQualifiedObject(IQualifiedObject target)
	{
		DecacheTarget(target);
		UnresolveRemovedQualifiedObject(target);
	}

	public override void AddQualifiedDependent(IQualifiedDependent source)
	{
		foreach (IQualifiedDependency dependency in source.Dependencies)
		{
			CacheSource(dependency);
			NotifyDependencyChanged(new DependencyChangedEventArgs(DependencyChangedReason.Added, dependency));
		}
		ResolveAddedQualifiedDependent(source);
	}

	public override void RemoveQualifiedDependent(IQualifiedDependent source)
	{
		foreach (IQualifiedDependency dependency in source.Dependencies)
		{
			DecacheSource(dependency);
		}
		UnresolveRemovedQualifiedDependent(source);
	}

	public override void DetachParentScope()
	{
		throw new InvalidOperationException("Cannot have a parent");
	}

	public override void AttachParentScope(IElementQualifiedScope parentScope)
	{
		throw new InvalidOperationException("Cannot have a parent");
	}

	public override void MergeChildScope(IElementQualifiedScope childScope)
	{
		MergeChildren(childScope);
	}

	public override void ExtractChildScope(IElementQualifiedScope childScope)
	{
		ExtractChildren(childScope);
	}

	public override void UpdateQualifiedObjectName(IQualifiedObject target, QualifiedName oldName)
	{
		UpdateTargetName(target, oldName);
	}

	public override void UpdateQualifiedDependencyTargetName(IQualifiedDependency dependency, QualifiedName oldTargetName, bool resolveShouldManagePostTransactionDelegate)
	{
		UpdateSourceTargetName(dependency, oldTargetName, resolveShouldManagePostTransactionDelegate);
	}
}
