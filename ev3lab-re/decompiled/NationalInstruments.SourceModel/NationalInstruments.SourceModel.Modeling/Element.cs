using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Modeling;

public abstract class Element : INotifyPropertyChanged
{
	private Element _parent;

	private ParentChildCollection _children;

	private MessageCollection _messages;

	private Documentation _documentation;

	private int _notifyAncestorDeletingCount;

	private int _notifyAncestorChangedCount;

	private bool _notifyDescendantChanged;

	private bool _locked;

	private string _facade = string.Empty;

	private bool _canHaveChildren = true;

	private static readonly EmptyParentChildrenCollection _emptyChildren = new EmptyParentChildrenCollection();

	public bool CanHaveChildren
	{
		get
		{
			return _canHaveChildren;
		}
		protected set
		{
			_canHaveChildren = value;
		}
	}

	public bool RequiresAncestorDeleting
	{
		get
		{
			return _notifyAncestorDeletingCount > 0;
		}
		set
		{
			if (value)
			{
				_notifyAncestorDeletingCount++;
			}
			else
			{
				if (_notifyAncestorDeletingCount == 0)
				{
					throw new InvalidOperationException("Cannot go negative");
				}
				_notifyAncestorDeletingCount--;
			}
			foreach (Element ancestor in GetAncestors())
			{
				ancestor.RequiresAncestorDeleting = value;
			}
		}
	}

	public bool RequiresAncestorChanged
	{
		get
		{
			return _notifyAncestorChangedCount > 0;
		}
		set
		{
			if (value)
			{
				_notifyAncestorChangedCount++;
			}
			else
			{
				if (_notifyAncestorChangedCount == 0)
				{
					throw new InvalidOperationException("Cannot go negative");
				}
				_notifyAncestorChangedCount--;
			}
			foreach (Element ancestor in GetAncestors())
			{
				ancestor.RequiresAncestorChanged = value;
			}
		}
	}

	public bool RequiresDescendantChanged
	{
		get
		{
			if (!_notifyDescendantChanged)
			{
				if (HasParent)
				{
					return Parent.RequiresDescendantChanged;
				}
				return false;
			}
			return true;
		}
		set
		{
			_notifyDescendantChanged = value;
		}
	}

	public bool HasParent => _parent != null;

	public Element Parent
	{
		get
		{
			return _parent;
		}
		internal set
		{
			_parent = value;
			OnPropertyChanged("Parent");
		}
	}

	public IParentChildCollection<Element> Children
	{
		get
		{
			if (!_canHaveChildren)
			{
				return _emptyChildren;
			}
			if (_children == null)
			{
				_children = new ParentChildCollection(this);
			}
			return _children;
		}
	}

	public string Facade
	{
		get
		{
			return _facade;
		}
		set
		{
			if (_facade != value)
			{
				string facade = _facade;
				_facade = value;
				TransactionRecruiter.EnlistPropertyItem(this, "Facade", facade, _facade, (string f, TransactionItemCallbackReason _) =>
				{
					_facade = f;
				}, TransactionHints.Visual);
			}
		}
	}

	public Documentation Documentation
	{
		get
		{
			if (_documentation == null)
			{
				_documentation = CreateDocumentation();
			}
			return _documentation;
		}
	}

	public abstract SourceFile File { get; }

	public bool InOpenFile
	{
		get
		{
			if (File != null)
			{
				return File.Parent != null;
			}
			return false;
		}
	}

	public abstract IModel Model { get; }

	public abstract IMessageGroupScope MessageScope { get; }

	public abstract ITransactionManager TransactionManager { get; }

	public abstract ITransactionRecruiter TransactionRecruiter { get; }

	public abstract IRuleRegistrar RuleRegistrar { get; }

	public bool Locked
	{
		get
		{
			return _locked;
		}
		set
		{
			_locked = value;
			OnPropertyChanged("Locked");
		}
	}

	public MessageCollection Messages
	{
		get
		{
			if (_messages == null)
			{
				_messages = new MessageCollection();
				if (MessageScope != null)
				{
					MessageScope.AllMessages.AddCollection(_messages);
				}
			}
			return _messages;
		}
	}

	public virtual bool CanDelete => true;

	public virtual string SchemaName => Model.ModelName;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	protected Element()
	{
		if (this is IQualifiedDependent || this is IQualifiedObject)
		{
			RequiresAncestorChanged = true;
		}
	}

	protected virtual Documentation CreateDocumentation()
	{
		return new Documentation(this);
	}

	public Message ReportMessage(MessageSeverity severity, string category, int code, params string[] arguments)
	{
		Message message = new Message(this, severity, category, code, arguments);
		Messages.Add(message);
		return message;
	}

	public Message ReportError(string category, int code, params string[] arguments)
	{
		return ReportMessage(MessageSeverity.Error, category, code, arguments);
	}

	public Message ReportWarning(string category, int code, params string[] arguments)
	{
		return ReportMessage(MessageSeverity.Warning, category, code, arguments);
	}

	public void Delete()
	{
		if (!CanDelete)
		{
			return;
		}
		OnDeleting();
		ForEachDescendantOfType((Element d) => d.RequiresAncestorDeleting, (Element d) =>
		{
			if (d.RequiresAncestorDeleting)
			{
				d.OnAncestorDeleting(this);
			}
		});
		Remove();
	}

	public bool Remove()
	{
		if (Parent != null)
		{
			return Parent.Children.Remove(this);
		}
		return false;
	}

	public virtual void OnRoutedTransactions(IEnumerable<TransactionItem> routedTransactions)
	{
	}

	public virtual void AcceptVisitor(IElementVisitor visitor)
	{
		visitor.VisitElement(this);
	}

	public Element GetCommonAncestor(Element element)
	{
		if (this == element)
		{
			return this;
		}
		if (Parent == element)
		{
			return element;
		}
		if (element.Parent == this)
		{
			return this;
		}
		if (!HasParent)
		{
			foreach (Element ancestor in element.GetAncestors())
			{
				if (this == ancestor)
				{
					return this;
				}
			}
			return null;
		}
		if (!element.HasParent)
		{
			foreach (Element ancestor2 in GetAncestors())
			{
				if (ancestor2 == element)
				{
					return element;
				}
			}
		}
		foreach (Element ancestor3 in GetAncestors())
		{
			if (ancestor3 == element)
			{
				return element;
			}
			foreach (Element ancestor4 in element.GetAncestors())
			{
				if (ancestor4 == this)
				{
					return this;
				}
				if (ancestor4 == ancestor3)
				{
					return ancestor3;
				}
			}
		}
		return null;
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public IEnumerable<Element> GetAncestors()
	{
		for (Element parent = Parent; parent != null; parent = parent.Parent)
		{
			yield return parent;
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "The method doesn't need a parameter")]
	public T GetFirstAncestorOfType<T>() where T : class
	{
		for (Element parent = Parent; parent != null; parent = parent.Parent)
		{
			if (parent is T result)
			{
				return result;
			}
		}
		return null;
	}

	[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "The method doesn't need a parameter")]
	public T GetFirstSelfAndAncestorOfType<T>() where T : class
	{
		for (Element element = this; element != null; element = element.Parent)
		{
			if (element is T result)
			{
				return result;
			}
		}
		return null;
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public IEnumerable<Element> GetSelfAndAncestors()
	{
		return Enumerable.Repeat(this, 1).Concat(GetAncestors());
	}

	public IEnumerable<Element> GetSelfAndDescendantsBreadthFirst(Predicate<Element> visitChildrenPredicate)
	{
		if (visitChildrenPredicate == null || visitChildrenPredicate(this))
		{
			return Enumerable.Repeat(this, 1).Concat(GetDescendantsBreadthFirst(visitChildrenPredicate));
		}
		return Enumerable.Repeat(this, 1);
	}

	public IEnumerable<Element> GetDescendantsBreadthFirst(Predicate<Element> visitChildrenPredicate)
	{
		Queue<Element> queue = new Queue<Element>(100);
		foreach (Element child in Children)
		{
			queue.Enqueue(child);
		}
		while (queue.Count > 0)
		{
			Element current2 = queue.Dequeue();
			yield return current2;
			if (visitChildrenPredicate != null && !visitChildrenPredicate(current2))
			{
				continue;
			}
			foreach (Element child2 in current2.Children)
			{
				queue.Enqueue(child2);
			}
		}
	}

	public IEnumerable<Element> GetSelfAndDescendantsDepthFirst(Predicate<Element> visitChildrenPredicate)
	{
		if (visitChildrenPredicate == null || visitChildrenPredicate(this))
		{
			return Enumerable.Repeat(this, 1).Concat(GetDescendantsDepthFirst(visitChildrenPredicate));
		}
		return Enumerable.Repeat(this, 1);
	}

	public IEnumerable<Element> GetDescendantsDepthFirst(Predicate<Element> visitChildrenPredicate)
	{
		Stack<Element> stack = new Stack<Element>(100);
		for (int num = Children.Count - 1; num >= 0; num--)
		{
			stack.Push(Children[num]);
		}
		while (stack.Count > 0)
		{
			Element element = stack.Pop();
			yield return element;
			if (visitChildrenPredicate == null || visitChildrenPredicate(element))
			{
				for (int num2 = element.Children.Count - 1; num2 >= 0; num2--)
				{
					stack.Push(element.Children[num2]);
				}
			}
		}
	}

	public void ForEachAncestorOfType<T>(Action<T> action) where T : class
	{
		for (Element parent = Parent; parent != null; parent = parent.Parent)
		{
			if (parent is T obj)
			{
				action(obj);
			}
		}
	}

	public void ForEachDescendantOfType<T>(Predicate<Element> recursePredicate, Action<T> action) where T : class
	{
		Stack<Element> stack = new Stack<Element>(100);
		for (int num = Children.Count - 1; num >= 0; num--)
		{
			if (!Children.IsAlias(Children[num]))
			{
				stack.Push(Children[num]);
			}
		}
		while (stack.Count > 0)
		{
			Element element = stack.Pop();
			if (element is T obj)
			{
				action(obj);
			}
			if (recursePredicate != null && !recursePredicate(element))
			{
				continue;
			}
			for (int num2 = element.Children.Count - 1; num2 >= 0; num2--)
			{
				if (!element.Children.IsAlias(element.Children[num2]))
				{
					stack.Push(element.Children[num2]);
				}
			}
		}
	}

	public void ForSelfAndEachDescendantOfType<T>(Predicate<Element> recursePredicate, Action<T> action) where T : class
	{
		if (recursePredicate != null && !recursePredicate(this))
		{
			return;
		}
		if (this is T obj)
		{
			action(obj);
		}
		Stack<Element> stack = new Stack<Element>(100);
		for (int num = Children.Count - 1; num >= 0; num--)
		{
			if (!Children.IsAlias(Children[num]))
			{
				stack.Push(Children[num]);
			}
		}
		while (stack.Count > 0)
		{
			Element element = stack.Pop();
			if (element is T obj2)
			{
				action(obj2);
			}
			if (recursePredicate != null && !recursePredicate(element))
			{
				continue;
			}
			for (int num2 = element.Children.Count - 1; num2 >= 0; num2--)
			{
				if (!element.Children.IsAlias(element.Children[num2]))
				{
					stack.Push(element.Children[num2]);
				}
			}
		}
	}

	public void ForSelfAndEachDescendantOfTypeBottomUp<T>(Predicate<Element> recursePredicate, Action<T> action) where T : class
	{
		if (recursePredicate != null && !recursePredicate(this))
		{
			return;
		}
		for (int num = Children.Count - 1; num >= 0; num--)
		{
			if (!Children.IsAlias(Children[num]))
			{
				Children[num].ForSelfAndEachDescendantOfTypeBottomUp(recursePredicate, action);
			}
		}
		if (this is T obj)
		{
			action(obj);
		}
	}

	public bool IsDescendantOf(Element possibleAncestor)
	{
		return possibleAncestor.IsAncestorOf(this);
	}

	public bool IsAncestorOf(Element possibleDescendant)
	{
		for (Element parent = possibleDescendant.Parent; parent != null; parent = parent.Parent)
		{
			if (parent == this)
			{
				return true;
			}
		}
		return false;
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "SourceFile", Justification = "TODO")]
	public CloneResult Clone()
	{
		if (File == null)
		{
			throw new InvalidOperationException("Cannot clone an element unless it is attached to a SourceFile");
		}
		return Clone(File.Host);
	}

	public CloneResult Clone(ICompositionHost compositionHost)
	{
		ElementSelection elementSelection = new ElementSelection();
		elementSelection.SelectedElements.Add(this);
		return elementSelection.Clone(compositionHost);
	}

	protected internal void ThrowIfLocked()
	{
		if (Locked)
		{
			throw new LockedElementException();
		}
	}

	private void ManageMessageGroupScope(Element oldParent)
	{
		IMessageGroupScope oldMessageScope = oldParent?.MessageScope;
		IMessageGroupScope newMessageScope = ((Parent == null) ? null : Parent.MessageScope);
		if (oldMessageScope == newMessageScope)
		{
			return;
		}
		if (oldMessageScope != null)
		{
			if (_messages != null)
			{
				oldMessageScope.AllMessages.RemoveCollection(_messages);
			}
			ForEachDescendantOfType(null, (Element d) =>
			{
				if (d._messages != null)
				{
					oldMessageScope.AllMessages.RemoveCollection(d._messages);
				}
			});
		}
		if (newMessageScope == null)
		{
			return;
		}
		if (_messages != null)
		{
			newMessageScope.AllMessages.AddCollection(_messages);
		}
		ForEachDescendantOfType(null, (Element d) =>
		{
			if (d._messages != null)
			{
				newMessageScope.AllMessages.AddCollection(d._messages);
			}
		});
	}

	protected void ManageModelRules(Element oldParent)
	{
		IRuleRegistrar ruleRegistrar = oldParent?.RuleRegistrar;
		IRuleRegistrar ruleRegistrar2 = ((Parent == null) ? null : Parent.RuleRegistrar);
		if (ruleRegistrar == ruleRegistrar2)
		{
			return;
		}
		if (ruleRegistrar == null && ruleRegistrar2 != null)
		{
			if (this is IModel model)
			{
				ruleRegistrar2.RegisterRulesForModel(model);
			}
			{
				foreach (IModel item in GetDescendantsDepthFirst(null).OfType<IModel>())
				{
					ruleRegistrar2.RegisterRulesForModel(item);
				}
				return;
			}
		}
		if ((ruleRegistrar == null || ruleRegistrar2 == null) && ruleRegistrar == null)
		{
		}
	}

	public virtual void OnPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal abstract ITransactionRecruiter ReleaseUnattachedRecruiter();

	protected virtual void OnDeleting()
	{
	}

	protected virtual void OnAncestorDeleting(Element ancestor)
	{
	}

	protected internal virtual void OnEveryParentChanged(Element oldParent, ParentChangeReason reason)
	{
		ManageMessageGroupScope(oldParent);
		ManageModelRules(oldParent);
		if (!RequiresAncestorChanged && !RequiresAncestorDeleting)
		{
			return;
		}
		if (oldParent != null)
		{
			for (Element element = oldParent; element != null; element = element.Parent)
			{
				if (element.RequiresAncestorChanged)
				{
					element._notifyAncestorChangedCount -= _notifyAncestorChangedCount;
				}
				if (element.RequiresAncestorDeleting)
				{
					element._notifyAncestorDeletingCount -= _notifyAncestorDeletingCount;
				}
			}
		}
		if (Parent == null)
		{
			return;
		}
		for (Element parent = Parent; parent != null; parent = parent.Parent)
		{
			if (RequiresAncestorChanged)
			{
				parent._notifyAncestorChangedCount += _notifyAncestorChangedCount;
			}
			if (RequiresAncestorDeleting)
			{
				parent._notifyAncestorDeletingCount += _notifyAncestorDeletingCount;
			}
		}
	}

	protected internal virtual void OnEveryAncestorChanged(Element newAncestor, Element oldAncestor, ParentChangeReason reason)
	{
		if (this is IQualifiedObject qualifiedObject)
		{
			ManageQualifiedObject(qualifiedObject, newAncestor, oldAncestor, reason);
		}
		if (this is IQualifiedDependent qualifiedDependent)
		{
			ManageQualifiedDependent(qualifiedDependent, newAncestor, oldAncestor);
		}
		if (this is IElementQualifiedScope scope)
		{
			ManageTransactedQualifiedScope(scope, newAncestor, oldAncestor);
		}
	}

	protected internal virtual void OnParentChanged(Element oldParent)
	{
		if (Parent == null)
		{
			return;
		}
		RootScope rootScope = Parent.GetFirstSelfAndAncestorOfType<RootScope>();
		if (rootScope != null)
		{
			ForSelfAndEachDescendantOfType(null, (Element e) =>
			{
				e.OnRootScopeChanged(rootScope);
			});
		}
	}

	protected internal virtual void OnAncestorChanged(Element newAncestor, Element oldAncestor)
	{
	}

	protected internal virtual void OnRootScopeChanged(RootScope oldRootScope)
	{
	}

	protected internal virtual void OnChildInserted(Element child)
	{
	}

	protected internal virtual void OnAliasInserted(Element item)
	{
	}

	protected internal virtual void OnChildRemoved(Element child, int index)
	{
	}

	protected internal virtual void OnAliasRemoved(Element removedAlias)
	{
	}

	protected internal virtual void OnDescendantInserted(Element descendant)
	{
	}

	protected internal virtual void OnDescendantRemoved(Element descendant, Element oldParent, int index)
	{
	}

	protected internal virtual void OnDescendantMoved(Element descendant, Element oldParent, int oldIndex)
	{
	}

	public virtual bool CheckModel(ValidationContext context)
	{
		return context.IsValid;
	}

	public virtual void EnsureModel(ValidationContext context)
	{
	}

	public virtual bool Validate(ValidationContext context)
	{
		CheckModel(context);
		return context.IsValid;
	}

	public IEnumerable<Element> Match(DPath path)
	{
		return path.Matches(this);
	}

	public virtual IMergeTarget FindMergeTarget()
	{
		return GetFirstSelfAndAncestorOfType<IMergeTarget>();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "reason", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	public void ManageQualifiedObject(IQualifiedObject qualifiedObject, Element newAncestor, Element oldAncestor, ParentChangeReason reason)
	{
		IElementQualifiedScope transactedQualifiedScope = GetTransactedQualifiedScope(newAncestor);
		IElementQualifiedScope transactedQualifiedScope2 = GetTransactedQualifiedScope(oldAncestor);
		if (transactedQualifiedScope2 != transactedQualifiedScope)
		{
			if (transactedQualifiedScope2 != null && qualifiedObject.ParentScope == null)
			{
				transactedQualifiedScope2.RemoveQualifiedObject(qualifiedObject);
			}
			if (transactedQualifiedScope != null && qualifiedObject.ParentScope == transactedQualifiedScope)
			{
				transactedQualifiedScope.AddQualifiedObject(qualifiedObject);
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	public void ManageQualifiedDependent(IQualifiedDependent qualifiedDependent, Element newAncestor, Element oldAncestor)
	{
		IElementQualifiedScope transactedQualifiedScope = GetTransactedQualifiedScope(newAncestor);
		IElementQualifiedScope transactedQualifiedScope2 = GetTransactedQualifiedScope(oldAncestor);
		if (transactedQualifiedScope2 != transactedQualifiedScope)
		{
			if (transactedQualifiedScope2 != null && qualifiedDependent.ParentScope == null)
			{
				transactedQualifiedScope2.RemoveQualifiedDependent(qualifiedDependent);
			}
			if (transactedQualifiedScope != null && qualifiedDependent.ParentScope == transactedQualifiedScope)
			{
				transactedQualifiedScope.AddQualifiedDependent(qualifiedDependent);
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void ManageTransactedQualifiedScope(IElementQualifiedScope scope, Element newAncestor, Element oldAncestor)
	{
		IElementQualifiedScope transactedQualifiedScope = GetTransactedQualifiedScope(newAncestor);
		IElementQualifiedScope transactedQualifiedScope2 = GetTransactedQualifiedScope(oldAncestor);
		if (transactedQualifiedScope != transactedQualifiedScope2)
		{
			if (transactedQualifiedScope2 != null && scope.ParentScope == null)
			{
				scope.DetachParentScope();
				transactedQualifiedScope2.ExtractChildScope(scope);
			}
			if (transactedQualifiedScope != null && scope.ParentScope == transactedQualifiedScope)
			{
				transactedQualifiedScope.MergeChildScope(scope);
				scope.AttachParentScope(transactedQualifiedScope);
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private static IElementQualifiedScope GetTransactedQualifiedScope(Element element)
	{
		for (Element element2 = element; element2 != null; element2 = element2.Parent)
		{
			if (element2 is IElementQualifiedScope)
			{
				return (IElementQualifiedScope)element2;
			}
		}
		return null;
	}
}
