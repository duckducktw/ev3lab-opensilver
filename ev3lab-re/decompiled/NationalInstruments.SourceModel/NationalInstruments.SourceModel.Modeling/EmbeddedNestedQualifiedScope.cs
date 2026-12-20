using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Modeling;

public class EmbeddedNestedQualifiedScope : EmbeddedQualifiedScopeBase
{
	private IElementQualifiedScope _cachedParentScope;

	public override IEnumerable<IQualifiedObject> AllQualifiedObjects
	{
		get
		{
			if (_cachedParentScope != null)
			{
				return _cachedParentScope.AllQualifiedObjects;
			}
			return Targets;
		}
	}

	public override IEnumerable<IQualifiedDependency> AllQualifiedDependencies
	{
		get
		{
			if (_cachedParentScope != null)
			{
				return _cachedParentScope.AllQualifiedDependencies;
			}
			return Sources;
		}
	}

	public EmbeddedNestedQualifiedScope(Element outerElement)
		: base(outerElement)
	{
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "1#", Justification = "TODO")]
	public override IEnumerable<IQualifiedObject> Resolve(QualifiedName scopeName, QualifiedName qualifiedName)
	{
		if (_cachedParentScope != null)
		{
			return _cachedParentScope.Resolve(scopeName, qualifiedName);
		}
		return ResolveWithCachedTargets(scopeName, qualifiedName);
	}

	public override void AddQualifiedObject(IQualifiedObject target)
	{
		if (_cachedParentScope != null)
		{
			_cachedParentScope.AddQualifiedObject(target);
			return;
		}
		CacheTarget(target);
		ResolveAddedQualifiedObject(target);
	}

	public override void RemoveQualifiedObject(IQualifiedObject target)
	{
		if (_cachedParentScope != null)
		{
			_cachedParentScope.RemoveQualifiedObject(target);
			return;
		}
		DecacheTarget(target);
		UnresolveRemovedQualifiedObject(target);
	}

	public override void AddQualifiedDependent(IQualifiedDependent source)
	{
		if (_cachedParentScope != null)
		{
			_cachedParentScope.AddQualifiedDependent(source);
			return;
		}
		foreach (IQualifiedDependency dependency in source.Dependencies)
		{
			CacheSource(dependency);
			NotifyDependencyChanged(new DependencyChangedEventArgs(DependencyChangedReason.Added, dependency));
		}
		ResolveAddedQualifiedDependent(source);
	}

	public override void RemoveQualifiedDependent(IQualifiedDependent source)
	{
		if (_cachedParentScope != null)
		{
			_cachedParentScope.RemoveQualifiedDependent(source);
			return;
		}
		foreach (IQualifiedDependency dependency in source.Dependencies)
		{
			DecacheSource(dependency);
		}
		UnresolveRemovedQualifiedDependent(source);
	}

	public override void DetachParentScope()
	{
		_cachedParentScope = null;
		RebuildCaches();
		RebuildRelationships();
	}

	public override void AttachParentScope(IElementQualifiedScope parentScope)
	{
		ClearRelationships();
		ClearCaches();
		_cachedParentScope = parentScope;
	}

	public override void ExtractChildScope(IElementQualifiedScope childScope)
	{
		if (_cachedParentScope != null)
		{
			_cachedParentScope.ExtractChildScope(childScope);
		}
		else
		{
			ExtractChildren(childScope);
		}
	}

	public override void MergeChildScope(IElementQualifiedScope childScope)
	{
		if (_cachedParentScope != null)
		{
			_cachedParentScope.MergeChildScope(childScope);
		}
		else
		{
			MergeChildren(childScope);
		}
	}

	public override void UpdateQualifiedObjectName(IQualifiedObject target, QualifiedName oldName)
	{
		if (_cachedParentScope != null)
		{
			_cachedParentScope.UpdateQualifiedObjectName(target, oldName);
		}
		else
		{
			UpdateTargetName(target, oldName);
		}
	}

	public override void UpdateQualifiedDependencyTargetName(IQualifiedDependency dependency, QualifiedName oldTargetName, bool resolveShouldManagePostTransactionDelegate)
	{
		if (_cachedParentScope != null)
		{
			_cachedParentScope.UpdateQualifiedDependencyTargetName(dependency, oldTargetName, resolveShouldManagePostTransactionDelegate);
		}
		else
		{
			UpdateSourceTargetName(dependency, oldTargetName, resolveShouldManagePostTransactionDelegate);
		}
	}
}
