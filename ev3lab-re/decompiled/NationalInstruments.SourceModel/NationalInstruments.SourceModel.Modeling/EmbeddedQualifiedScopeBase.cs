using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("Microsoft.Design", "CA1001:TypesThatOwnDisposableFieldsShouldBeDisposable", Justification = "BatchLoadContext is a transitory object that should nevery be disposed direclty this type")]
public abstract class EmbeddedQualifiedScopeBase : IElementQualifiedScope, IQualifiedScope, IQualifiedObject
{
	private readonly Element _outerElement;

	private QualifiedName _name = QualifiedName.Empty;

	private Dictionary<string, List<IQualifiedObject>> _descendantTargets = new Dictionary<string, List<IQualifiedObject>>();

	private Dictionary<string, List<IQualifiedDependency>> _descendantSources = new Dictionary<string, List<IQualifiedDependency>>();

	private Dictionary<IQualifiedObject, List<TransactedQualifiedRelationship>> _targetRelationships = new Dictionary<IQualifiedObject, List<TransactedQualifiedRelationship>>();

	private Dictionary<IQualifiedDependency, List<TransactedQualifiedRelationship>> _sourceRelationships = new Dictionary<IQualifiedDependency, List<TransactedQualifiedRelationship>>();

	private EventHandler<DependencyChangedEventArgs> _dependencyChanged;

	private List<IElementQualifiedScope> _cachedChildScopes = new List<IElementQualifiedScope>();

	private BatchLoadContext _batchLoadContext;

	public IElementQualifiedScope OuterElementScope => (IElementQualifiedScope)_outerElement;

	public QualifiedName Name
	{
		get
		{
			return _name;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!_name.Equals(value))
			{
				QualifiedName name = _name;
				SetNameField(value);
				_outerElement.TransactionRecruiter.EnlistPropertyItem(_outerElement, "Name", name, _name, (QualifiedName n, TransactionItemCallbackReason _) =>
				{
					SetNameField(n);
				}, TransactionHints.Semantic);
			}
		}
	}

	public IQualifiedScope ParentScope => _outerElement.GetParentScope();

	public bool Partial { get; set; }

	public IEnumerable<IQualifiedScope> ChildScopes => _outerElement.GetDescendantsDepthFirst((Element d) => !(d is IQualifiedScope)).OfType<IQualifiedScope>();

	public IEnumerable<IQualifiedObject> QualifiedObjects => AllQualifiedObjects.Where((IQualifiedObject t) => t.ParentScope == _outerElement);

	public IEnumerable<IQualifiedDependency> QualifiedDependencies => AllQualifiedDependencies.Where((IQualifiedDependency t) => t.Dependent.ParentScope == _outerElement);

	public abstract IEnumerable<IQualifiedObject> AllQualifiedObjects { get; }

	public abstract IEnumerable<IQualifiedDependency> AllQualifiedDependencies { get; }

	public IEnumerable<QualifiedRelationship> AllRelationships
	{
		get
		{
			foreach (TransactedQualifiedRelationship r in _targetRelationships.SelectMany((KeyValuePair<IQualifiedObject, List<TransactedQualifiedRelationship>> keyValuePair) => keyValuePair.Value))
			{
				yield return new QualifiedRelationship(r.TransactedSource.Object, r.TransactedTarget.Object);
			}
		}
	}

	protected IEnumerable<IQualifiedObject> Targets => _descendantTargets.Values.SelectMany((List<IQualifiedObject> v) => v);

	protected IEnumerable<IQualifiedDependency> Sources => _descendantSources.Values.SelectMany((List<IQualifiedDependency> v) => v);

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event EventHandler<DependencyChangedEventArgs> DependencyChanged
	{
		add
		{
			value.VerifyArgumentIsNotNull("value");
			_dependencyChanged = (EventHandler<DependencyChangedEventArgs>)Delegate.Combine(_dependencyChanged, value);
		}
		remove
		{
			value.VerifyArgumentIsNotNull("value");
			_dependencyChanged = (EventHandler<DependencyChangedEventArgs>)Delegate.Remove(_dependencyChanged, value);
		}
	}

	protected EmbeddedQualifiedScopeBase(Element outerElement)
	{
		if (outerElement == null)
		{
			throw new ArgumentNullException("outerElement");
		}
		_outerElement = outerElement;
	}

	public void ResolveDependencies()
	{
		foreach (IQualifiedDependency item in _descendantSources.SelectMany((KeyValuePair<string, List<IQualifiedDependency>> d) => d.Value))
		{
			foreach (IQualifiedObject target in GetTargets(item))
			{
				if (!HasRelationship(item, target))
				{
					EmbeddedQualifiedScopeWork embeddedQualifiedScopeWork = CreateResolveWork(target, item, resolveShouldManagePostTransactionDelegate: true);
					embeddedQualifiedScopeWork.ExecuteWork();
				}
			}
		}
	}

	public abstract IEnumerable<IQualifiedObject> Resolve(QualifiedName targetScopeName, QualifiedName targetName);

	public IEnumerable<IQualifiedDependency> GetDependencySources(IQualifiedObject target)
	{
		if (_targetRelationships.TryGetValue(target, out var value))
		{
			return value.Select((TransactedQualifiedRelationship r) => r.TransactedSource.Object);
		}
		return Enumerable.Empty<IQualifiedDependency>();
	}

	public IEnumerable<IQualifiedObject> GetDependencyTargets(IQualifiedDependency source)
	{
		if (_sourceRelationships.TryGetValue(source, out var value))
		{
			return value.Select((TransactedQualifiedRelationship r) => r.TransactedTarget.Object);
		}
		return Enumerable.Empty<IQualifiedObject>();
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "2#", Justification = "TODO")]
	public string GetUniqueName(string baseName, Func<string, string> transform, StringComparison comparisonMode)
	{
		return GetUniqueNameAvoidingReservedNames(baseName, transform, comparisonMode, null);
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "2#", Justification = "TODO")]
	public string GetUniqueNameAvoidingReservedNames(string baseName, Func<string, string> transform, StringComparison comparisonMode, IEnumerable<QualifiedName> reservedNames)
	{
		string name = baseName;
		int num = 2;
		List<IQualifiedObject> source = QualifiedObjects.ToList();
		IEnumerable<QualifiedName> source2 = source.Select((IQualifiedObject t) => t.Name).Concat((reservedNames == null) ? Enumerable.Empty<QualifiedName>() : reservedNames);
		baseName = ((!Regex.Match(baseName, ".* 0[0-9]+$").Success) ? baseName.TrimEnd(new char[10] { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' }) : baseName);
		baseName += ((!string.IsNullOrEmpty(baseName) && baseName[baseName.Length - 1] != ' ') ? " " : string.Empty);
		while (true)
		{
			IEnumerable<QualifiedName> source3 = source2.Where((QualifiedName t) => t.TestEquality(new QualifiedName((transform != null) ? transform(name) : name), comparisonMode));
			if (!source3.Any())
			{
				break;
			}
			name = baseName + num.ToString(new NumberFormatInfo());
			num++;
		}
		return name;
	}

	public abstract void AddQualifiedObject(IQualifiedObject target);

	public abstract void RemoveQualifiedObject(IQualifiedObject target);

	public abstract void AddQualifiedDependent(IQualifiedDependent source);

	public abstract void RemoveQualifiedDependent(IQualifiedDependent source);

	public abstract void DetachParentScope();

	public abstract void AttachParentScope(IElementQualifiedScope parentScope);

	public abstract void ExtractChildScope(IElementQualifiedScope childScope);

	public abstract void MergeChildScope(IElementQualifiedScope childScope);

	public abstract void UpdateQualifiedObjectName(IQualifiedObject target, QualifiedName oldName);

	public abstract void UpdateQualifiedDependencyTargetName(IQualifiedDependency dependency, QualifiedName oldTargetName, bool resolveShouldManagePostTransactionDelegate);

	public void NotifyDependencyChanged(DependencyChangedEventArgs e)
	{
		if (e.Dependency.Dependent.ParentScope == _outerElement)
		{
			_dependencyChanged?.Invoke(this, e);
			return;
		}
		foreach (IElementQualifiedScope cachedChildScope in _cachedChildScopes)
		{
			cachedChildScope.NotifyDependencyChanged(e);
		}
	}

	public BatchLoadContext BeginBatchLoad()
	{
		if (_batchLoadContext != null)
		{
			throw new InvalidOperationException("Cannot nest batch loads");
		}
		_batchLoadContext = new BatchLoadContext(this);
		return _batchLoadContext;
	}

	internal void EndBatchLoad(BatchLoadContext batchLoadContext, IEnumerable<EmbeddedQualifiedScopeWork> works)
	{
		if (_batchLoadContext != batchLoadContext)
		{
			throw new InvalidOperationException("Cannot nest batch loads");
		}
		_batchLoadContext = null;
		IEnumerable<ITransactionManager> source = works.SelectMany((EmbeddedQualifiedScopeWork w) => w.TransactionManagers).Distinct();
		IEnumerable<IGrouping<BeginTransactionState, ITransactionManager>> source2 = from tm in source
			group tm by tm.ShouldBeginTransaction();
		if (source2.Any((IGrouping<BeginTransactionState, ITransactionManager> s) => s.Key == BeginTransactionState.CannotBeginOne))
		{
			throw new InvalidOperationException("Cannot commit the batch load because one of the transaction managers is busy");
		}
		IEnumerable<ITransactionManager> source3 = source2.Where((IGrouping<BeginTransactionState, ITransactionManager> s) => s.Key == BeginTransactionState.ShouldBeginTransaction).SelectMany((IGrouping<BeginTransactionState, ITransactionManager> s) => s);
		List<IActiveTransaction> list = source3.Select((ITransactionManager t) => t.BeginTransaction("Batch Resolve", TransactionPurpose.NonUser)).ToList();
		try
		{
			foreach (EmbeddedQualifiedScopeWork work in works)
			{
				work.ExecuteWorkInTransaction();
				if (work.IsSpanning)
				{
					work.ManagePostTransactionDelegate();
				}
			}
			list.ForEach((IActiveTransaction t) =>
			{
				t.Commit();
			});
		}
		catch
		{
			list.ForEach((IActiveTransaction t) =>
			{
				t.Cancel();
			});
			throw;
		}
	}

	internal void CompleteTransactedResolve(TransactedObject<IQualifiedDependency> source, TransactedObject<IQualifiedObject> target)
	{
		CacheTransactedRelationships(source, target);
		NotifyDependencyChanged(new DependencyChangedEventArgs(DependencyChangedReason.Resolved, source.Object));
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "reason", Justification = "TODO")]
	internal void CompleteTransactedUnresolve(TransactedObject<IQualifiedDependency> source, TransactedObject<IQualifiedObject> target, DependencyUnresolveReason reason)
	{
		DecacheTransactedRelationship(source, target);
		NotifyDependencyChanged(new DependencyChangedEventArgs(DependencyChangedReason.Unresolved, source.Object));
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "oldName", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "target", Justification = "TODO")]
	internal void CompleteTransactedNameChange(TransactedObject<IQualifiedDependency> source, TransactedObject<IQualifiedObject> target, QualifiedName oldName)
	{
		DecacheSourceByName(source.Object, oldName);
		CacheSource(source.Object);
		NotifyDependencyChanged(new DependencyChangedEventArgs(DependencyChangedReason.Resolved, source.Object));
	}

	protected void AddChildScope(IElementQualifiedScope scope)
	{
		_cachedChildScopes.Add(scope);
	}

	protected void RemoveChildScope(IElementQualifiedScope scope)
	{
		_cachedChildScopes.Remove(scope);
	}

	protected IEnumerable<IQualifiedObject> ResolveWithCachedTargets(QualifiedName sourceScopeName, QualifiedName sourceName)
	{
		if (!_descendantTargets.TryGetValue(sourceName.Leaf, out var targets))
		{
			yield break;
		}
		QualifiedName sourcePrefixName = sourceName.Branch;
		foreach (IQualifiedObject target in targets)
		{
			IQualifiedObject qualifiedObject = ((target.ParentScope == null) ? target : target.ParentScope);
			if (IsResolvingMatch(sourceScopeName, sourcePrefixName, qualifiedObject.MakeAbsoluteQualifiedName()))
			{
				yield return target;
			}
		}
	}

	protected void ResolveAddedQualifiedObject(IQualifiedObject target)
	{
		List<IQualifiedDependency> newSources = GetNewSources(target, Enumerable.Empty<IQualifiedDependency>());
		if (newSources.Any())
		{
			QueueResolve(target, newSources);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Unresolve", Justification = "TODO")]
	protected void UnresolveRemovedQualifiedObject(IQualifiedObject target)
	{
		if (_targetRelationships.TryGetValue(target, out var value))
		{
			QueueUnresolve(value, DependencyUnresolveReason.Deleted);
		}
	}

	protected void ResolveAddedQualifiedDependent(IQualifiedDependent source)
	{
		foreach (IQualifiedDependency dependency in source.Dependencies)
		{
			IEnumerable<IQualifiedObject> targets = GetTargets(dependency);
			if (targets.Any())
			{
				QueueResolve(targets, dependency, resolveShouldManagePostTransactionDelegate: true);
			}
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Unresolve", Justification = "TODO")]
	protected void UnresolveRemovedQualifiedDependent(IQualifiedDependent source)
	{
		foreach (IQualifiedDependency dependency in source.Dependencies)
		{
			UnresolveRemovedQualifiedDependency(dependency);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Unresolve", Justification = "TODO")]
	protected void UnresolveRemovedQualifiedDependency(IQualifiedDependency source)
	{
		if (_sourceRelationships.TryGetValue(source, out var value))
		{
			QueueUnresolve(value, DependencyUnresolveReason.Deleted);
		}
	}

	protected void RebuildCaches()
	{
		IEnumerable<IQualifiedObject> enumerable = _outerElement.GetDescendantsDepthFirst(null).OfType<IQualifiedObject>();
		foreach (IQualifiedObject item in enumerable)
		{
			CacheTarget(item);
		}
		IEnumerable<IQualifiedDependent> enumerable2 = _outerElement.GetDescendantsDepthFirst(null).OfType<IQualifiedDependent>();
		foreach (IQualifiedDependent item2 in enumerable2)
		{
			foreach (IQualifiedDependency dependency in item2.Dependencies)
			{
				CacheSource(dependency);
			}
		}
	}

	protected void ClearCaches()
	{
		_descendantTargets.Clear();
		_descendantSources.Clear();
	}

	protected void RebuildRelationships()
	{
		foreach (IQualifiedObject item in _descendantTargets.SelectMany((KeyValuePair<string, List<IQualifiedObject>> t) => t.Value))
		{
			List<IQualifiedDependency> newSources = GetNewSources(item, Enumerable.Empty<IQualifiedDependency>());
			foreach (IQualifiedDependency item2 in newSources)
			{
				CacheTransactedRelationships(ToTransactedObject(item2), ToTransactedObject(item));
			}
		}
	}

	protected void ClearRelationships()
	{
		_sourceRelationships.Clear();
		_targetRelationships.Clear();
	}

	protected void CacheSources(IQualifiedDependent source)
	{
		foreach (IQualifiedDependency dependency in source.Dependencies)
		{
			if (!_descendantSources.TryGetValue(dependency.Name.Leaf, out var value))
			{
				value = new List<IQualifiedDependency>();
				_descendantSources.Add(dependency.Name.Leaf, value);
			}
			value.Add(dependency);
		}
	}

	protected void CacheSource(IQualifiedDependency source)
	{
		if (!_descendantSources.TryGetValue(source.Name.Leaf, out var value))
		{
			value = new List<IQualifiedDependency>();
			_descendantSources.Add(source.Name.Leaf, value);
		}
		value.Add(source);
	}

	protected void CacheTarget(IQualifiedObject target)
	{
		if (!_descendantTargets.TryGetValue(target.Name.Leaf, out var value))
		{
			value = new List<IQualifiedObject>();
			_descendantTargets.Add(target.Name.Leaf, value);
		}
		if (!value.Contains(target))
		{
			value.Add(target);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Decache", Justification = "TODO")]
	protected bool DecacheSource(IQualifiedDependency source)
	{
		return DecacheSourceByName(source, source.Name);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Decache", Justification = "TODO")]
	protected bool DecacheTarget(IQualifiedObject target)
	{
		return DecacheTargetByName(target, target.Name);
	}

	protected void UpdateTargetName(IQualifiedObject target, QualifiedName oldName)
	{
		DecacheTargetByName(target, oldName);
		CacheTarget(target);
		if (_targetRelationships.TryGetValue(target, out var value))
		{
			QueueNameChange(value, oldName);
		}
		else
		{
			value = new List<TransactedQualifiedRelationship>();
		}
		List<IQualifiedDependency> newSources = GetNewSources(target, value.Select((TransactedQualifiedRelationship r) => r.TransactedSource.Object));
		if (newSources.Any())
		{
			QueueResolve(target, newSources);
		}
	}

	protected void UpdateSourceTargetName(IQualifiedDependency source, QualifiedName oldTargetName, bool resolveShouldManagePostTransactionDelegate)
	{
		DecacheSourceByName(source, oldTargetName);
		CacheSource(source);
		UnresolveRemovedQualifiedDependency(source);
		IEnumerable<IQualifiedObject> targets = GetTargets(source);
		if (targets.Any())
		{
			QueueResolve(targets, source, resolveShouldManagePostTransactionDelegate);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Decache", Justification = "TODO")]
	protected void DecacheExtractingScope(IEnumerable<IQualifiedObject> targets, IEnumerable<IQualifiedDependency> sources)
	{
		foreach (IQualifiedObject target in targets)
		{
			DecacheTarget(target);
		}
		foreach (IQualifiedDependency source in sources)
		{
			DecacheSource(source);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Unresolve", Justification = "TODO")]
	protected void UnresolveExtractingScope(IEnumerable<IQualifiedObject> targets, IEnumerable<IQualifiedDependency> sources)
	{
		List<TransactedQualifiedRelationship> list = new List<TransactedQualifiedRelationship>();
		foreach (IQualifiedObject target in targets)
		{
			if (_targetRelationships.TryGetValue(target, out var value))
			{
				list.AddRange(value);
			}
		}
		foreach (IQualifiedDependency source in sources)
		{
			if (_sourceRelationships.TryGetValue(source, out var value2))
			{
				list.AddRange(value2);
			}
		}
		QueueUnresolve(list, DependencyUnresolveReason.Deleted);
	}

	protected void CacheMergingScope(IEnumerable<IQualifiedObject> targets, IEnumerable<IQualifiedDependency> sources)
	{
		foreach (IQualifiedObject target in targets)
		{
			CacheTarget(target);
		}
		foreach (IQualifiedDependency source in sources)
		{
			CacheSource(source);
		}
	}

	protected void ResolveMergingScope(IEnumerable<QualifiedRelationship> relationships, IEnumerable<IQualifiedObject> targets, IEnumerable<IQualifiedDependency> sources)
	{
		foreach (QualifiedRelationship relationship in relationships)
		{
			CacheTransactedRelationships(ToTransactedObject(relationship.Source), ToTransactedObject(relationship.Target));
		}
		ResolveDependencies(targets, sources);
		foreach (IQualifiedObject target in targets)
		{
			List<IQualifiedDependency> newSources = GetNewSources(target, Enumerable.Empty<IQualifiedDependency>());
			if (newSources.Any())
			{
				QueueResolve(target, newSources);
			}
		}
		foreach (IQualifiedDependency source in sources)
		{
			IEnumerable<IQualifiedObject> targets2 = GetTargets(source);
			if (targets2.Any())
			{
				QueueResolve(targets2, source, resolveShouldManagePostTransactionDelegate: true);
			}
		}
	}

	protected void ExtractChildren(IElementQualifiedScope childScope)
	{
		RemoveChildScope(childScope);
		DecacheExtractingScope(childScope.AllQualifiedObjects, childScope.AllQualifiedDependencies);
		UnresolveExtractingScope(childScope.AllQualifiedObjects, childScope.AllQualifiedDependencies);
	}

	protected void MergeChildren(IElementQualifiedScope childScope)
	{
		ResolveMergingScope(childScope.AllRelationships, childScope.AllQualifiedObjects, childScope.AllQualifiedDependencies);
		CacheMergingScope(childScope.AllQualifiedObjects, childScope.AllQualifiedDependencies);
		AddChildScope(childScope);
	}

	private EmbeddedQualifiedScopeWork CreateResolveWork(IQualifiedObject target, IQualifiedDependency source, bool resolveShouldManagePostTransactionDelegate)
	{
		return new EmbeddedQualifiedScopeResolve(this, ToTransactedObject(target), ToTransactedObject(source), resolveShouldManagePostTransactionDelegate);
	}

	private void QueueResolve(IQualifiedObject target, List<IQualifiedDependency> sources)
	{
		foreach (IQualifiedDependency source in sources)
		{
			QueueResolve(target, source);
		}
	}

	private void QueueResolve(IQualifiedObject target, IQualifiedDependency source)
	{
		QueueWork(CreateResolveWork(target, source, resolveShouldManagePostTransactionDelegate: true));
	}

	private void QueueResolve(IEnumerable<IQualifiedObject> targets, IQualifiedDependency source, bool resolveShouldManagePostTransactionDelegate)
	{
		foreach (IQualifiedObject target in targets)
		{
			QueueWork(CreateResolveWork(target, source, resolveShouldManagePostTransactionDelegate));
		}
	}

	private void QueueNameChange(List<TransactedQualifiedRelationship> relationships, QualifiedName oldTargetName)
	{
		foreach (TransactedQualifiedRelationship item in relationships.ToList())
		{
			QueueWork(new EmbeddedQualifiedScopeNameChange(this, item.TransactedTarget, item.TransactedSource, oldTargetName));
		}
	}

	private void QueueUnresolve(List<TransactedQualifiedRelationship> relationships, DependencyUnresolveReason reason)
	{
		foreach (TransactedQualifiedRelationship item in relationships.ToList())
		{
			QueueWork(new EmbeddedQualifiedScopeUnresolve(this, item.TransactedTarget, item.TransactedSource, reason));
		}
	}

	private void QueueWork(EmbeddedQualifiedScopeWork op)
	{
		if (_batchLoadContext == null)
		{
			if (op.CanTransact)
			{
				op.ExecuteWork();
			}
		}
		else
		{
			_batchLoadContext.BatchRelationshipWork(op);
		}
	}

	private static TransactedObject<IQualifiedObject> ToTransactedObject(IQualifiedObject o)
	{
		if (o is Element element)
		{
			return new TransactedObject<IQualifiedObject>(o, element.TransactionManager);
		}
		return new TransactedObject<IQualifiedObject>(o);
	}

	private static TransactedObject<IQualifiedDependency> ToTransactedObject(IQualifiedDependency d)
	{
		if (d.Dependent is Element element)
		{
			return new TransactedObject<IQualifiedDependency>(d, element.TransactionManager);
		}
		return new TransactedObject<IQualifiedDependency>(d);
	}

	private bool DecacheSourceByName(IQualifiedDependency source, QualifiedName oldName)
	{
		if (_descendantSources.TryGetValue(oldName.Leaf, out var value))
		{
			return value.Remove(source);
		}
		return false;
	}

	private bool DecacheTargetByName(IQualifiedObject target, QualifiedName name)
	{
		if (_descendantTargets.TryGetValue(name.Leaf, out var value))
		{
			return value.Remove(target);
		}
		return false;
	}

	private void CacheTransactedRelationships(TransactedObject<IQualifiedDependency> source, TransactedObject<IQualifiedObject> target)
	{
		if (!_targetRelationships.TryGetValue(target.Object, out var value))
		{
			value = new List<TransactedQualifiedRelationship>();
			_targetRelationships.Add(target.Object, value);
		}
		if (!_sourceRelationships.TryGetValue(source.Object, out var value2))
		{
			value2 = new List<TransactedQualifiedRelationship>();
			_sourceRelationships.Add(source.Object, value2);
		}
		TransactedQualifiedRelationship item = new TransactedQualifiedRelationship(target, source);
		value.Add(item);
		value2.Add(item);
	}

	private void DecacheTransactedRelationship(TransactedObject<IQualifiedDependency> source, TransactedObject<IQualifiedObject> target)
	{
		if (_targetRelationships.TryGetValue(target.Object, out var value))
		{
			TransactedQualifiedRelationship transactedQualifiedRelationship = value.FirstOrDefault((TransactedQualifiedRelationship r) => r.TransactedSource == source && r.TransactedTarget == target);
			if (transactedQualifiedRelationship != null)
			{
				value.Remove(transactedQualifiedRelationship);
				if (value.Count == 0)
				{
					_targetRelationships.Remove(target.Object);
				}
			}
		}
		if (!_sourceRelationships.TryGetValue(source.Object, out var value2))
		{
			return;
		}
		TransactedQualifiedRelationship transactedQualifiedRelationship2 = value2.FirstOrDefault((TransactedQualifiedRelationship r) => r.TransactedSource == source && r.TransactedTarget == target);
		if (transactedQualifiedRelationship2 != null)
		{
			value2.Remove(transactedQualifiedRelationship2);
			if (value2.Count == 0)
			{
				_sourceRelationships.Remove(source.Object);
			}
		}
	}

	private List<IQualifiedDependency> GetNewSources(IQualifiedObject target, IEnumerable<IQualifiedDependency> sourceExceptList)
	{
		List<IQualifiedDependency> list = new List<IQualifiedDependency>();
		QualifiedName targetScopeName = ((target.ParentScope == null) ? QualifiedName.Root : target.ParentScope.MakeAbsoluteQualifiedName());
		if (_descendantSources.TryGetValue(target.Name.Leaf, out var value))
		{
			foreach (IQualifiedDependency item in (sourceExceptList == null) ? value : value.Except(sourceExceptList))
			{
				QualifiedName sourceScopeName = null;
				QualifiedName sourcePrefixName = QualifiedName.Empty;
				GetDependencyNames(item, out sourceScopeName, out sourcePrefixName);
				if (IsResolvingMatch(sourceScopeName, sourcePrefixName, targetScopeName) && !item.QualifiedObjects.Contains(target) && item.CanResolve(target))
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private IEnumerable<IQualifiedDependency> GetExistingSources(IQualifiedObject target, QualifiedName oldName)
	{
		List<IQualifiedDependency> list = new List<IQualifiedDependency>();
		if (_descendantSources.TryGetValue(oldName.Leaf, out var value))
		{
			foreach (IQualifiedDependency item in value)
			{
				if (item.QualifiedObjects.Contains(target))
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	private IEnumerable<IQualifiedObject> GetTargets(IQualifiedDependency source)
	{
		return GetTargets(source, _descendantTargets);
	}

	private static IEnumerable<IQualifiedObject> GetTargets(IQualifiedDependency source, IDictionary<string, List<IQualifiedObject>> targets)
	{
		QualifiedName sourceScopeName = null;
		QualifiedName sourcePrefixName = QualifiedName.Empty;
		GetDependencyNames(source, out sourceScopeName, out sourcePrefixName);
		if (!targets.TryGetValue(source.Name.Leaf, out var possibleTargets))
		{
			yield break;
		}
		foreach (IQualifiedObject target in possibleTargets)
		{
			if (IsResolvingMatch(targetScopeName: (target.ParentScope == null) ? QualifiedName.Root : target.ParentScope.MakeAbsoluteQualifiedName(), sourceScopeName: sourceScopeName, sourcePrefixName: sourcePrefixName) && source.CanResolve(target))
			{
				yield return target;
			}
		}
	}

	private static void GetDependencyNames(IQualifiedDependency source, out QualifiedName sourceScopeName, out QualifiedName sourcePrefixName)
	{
		sourcePrefixName = QualifiedName.Empty;
		if (source.Name.IsAbsolute)
		{
			sourceScopeName = source.Name.Branch;
			return;
		}
		if (source.Name.IsLeaf)
		{
			sourceScopeName = source.Dependent.ParentScope.MakeAbsoluteQualifiedName();
			return;
		}
		sourcePrefixName = source.Name.Branch;
		sourceScopeName = source.Dependent.ParentScope.MakeAbsoluteQualifiedName();
	}

	private static bool IsResolvingMatch(QualifiedName sourceScopeName, QualifiedName sourcePrefixName, QualifiedName targetScopeName)
	{
		if (sourcePrefixName != QualifiedName.Empty)
		{
			if (sourcePrefixName.Equals(targetScopeName))
			{
				return true;
			}
			if (targetScopeName.TryTrimLeaf(sourcePrefixName, out var remainingBranch))
			{
				if (remainingBranch.Equals(sourceScopeName))
				{
					return true;
				}
				if (sourceScopeName.TryTrim(remainingBranch, out var _))
				{
					return true;
				}
			}
			return false;
		}
		if (sourceScopeName.Equals(targetScopeName) || sourceScopeName.TryTrim(targetScopeName, out var _))
		{
			return true;
		}
		return false;
	}

	private void SetNameField(QualifiedName newName)
	{
		QualifiedName name = _name;
		_name = newName;
		if (_outerElement.GetParentScope() is IElementQualifiedScope elementQualifiedScope)
		{
			elementQualifiedScope.UpdateQualifiedObjectName((IQualifiedObject)_outerElement, name);
		}
	}

	private bool HasRelationship(IQualifiedDependency source, IQualifiedObject target)
	{
		if (_targetRelationships.TryGetValue(target, out var value))
		{
			return value.Any((TransactedQualifiedRelationship r) => r.TransactedSource.Object == source);
		}
		return false;
	}

	private void ResolveDependencies(IEnumerable<IQualifiedObject> targets, IEnumerable<IQualifiedDependency> sources)
	{
		Dictionary<string, List<IQualifiedObject>> targets2 = IndexTargets(targets);
		foreach (IQualifiedDependency source in sources)
		{
			foreach (IQualifiedObject target in GetTargets(source, targets2))
			{
				if (!HasRelationship(source, target))
				{
					QueueResolve(target, source);
				}
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private Dictionary<string, List<IQualifiedObject>> IndexTargets(IEnumerable<IQualifiedObject> targets)
	{
		Dictionary<string, List<IQualifiedObject>> dictionary = new Dictionary<string, List<IQualifiedObject>>();
		foreach (IQualifiedObject target in targets)
		{
			if (!dictionary.TryGetValue(target.Name.Leaf, out var value))
			{
				value = new List<IQualifiedObject>();
				dictionary.Add(target.Name.Leaf, value);
			}
			value.Add(target);
		}
		return dictionary;
	}
}
