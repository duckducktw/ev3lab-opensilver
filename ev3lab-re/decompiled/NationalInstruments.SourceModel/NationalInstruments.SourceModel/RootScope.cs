using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel;

[Export(typeof(RootScope))]
[PartCreationPolicy(CreationPolicy.NonShared)]
public sealed class RootScope : Element, IElementQualifiedScope, IQualifiedScope, IQualifiedObject, IMessageGroupScope
{
	private MessageGroup _messageGroup;

	private EmbeddedRootQualifiedScope _embeddedScope;

	[Import]
	public ICompositionHost Host { get; set; }

	public override SourceFile File => null;

	public override IMessageGroupScope MessageScope => this;

	public override IModel Model => null;

	public override ITransactionManager TransactionManager => null;

	public override ITransactionRecruiter TransactionRecruiter => NullRecruiter.Current;

	public override IRuleRegistrar RuleRegistrar => null;

	public QualifiedName Name
	{
		get
		{
			return QualifiedName.Root;
		}
		set
		{
			throw new InvalidOperationException("Cannot change the name of the root scope");
		}
	}

	public IQualifiedScope ParentScope => null;

	public bool Partial
	{
		get
		{
			return false;
		}
		set
		{
			throw new InvalidOperationException();
		}
	}

	public IEnumerable<IQualifiedScope> ChildScopes => _embeddedScope.ChildScopes;

	public IEnumerable<IQualifiedObject> QualifiedObjects => _embeddedScope.QualifiedObjects;

	public IEnumerable<IQualifiedDependency> QualifiedDependencies => _embeddedScope.QualifiedDependencies;

	IEnumerable<IQualifiedObject> IElementQualifiedScope.AllQualifiedObjects => _embeddedScope.AllQualifiedObjects;

	IEnumerable<IQualifiedDependency> IElementQualifiedScope.AllQualifiedDependencies => _embeddedScope.AllQualifiedDependencies;

	IEnumerable<QualifiedRelationship> IElementQualifiedScope.AllRelationships => _embeddedScope.AllRelationships;

	public IMessageGroupScope ParentMessageGroupScope => null;

	public MessageGroup AllMessages
	{
		get
		{
			if (_messageGroup == null)
			{
				_messageGroup = new MessageGroup();
			}
			return _messageGroup;
		}
	}

	public event EventHandler<ResolveFailedEventArgs> ResolveFailed;

	public event EventHandler<DependencyChangedEventArgs> DependencyChanged
	{
		add
		{
			_embeddedScope.DependencyChanged += value;
		}
		remove
		{
			_embeddedScope.DependencyChanged -= value;
		}
	}

	public RootScope()
	{
		_embeddedScope = new EmbeddedRootQualifiedScope(this);
	}

	public BatchLoadContext BeginBatchLoad()
	{
		return _embeddedScope.BeginBatchLoad();
	}

	public void ResolveDependencies()
	{
		_embeddedScope.ResolveDependencies();
	}

	public void RegisterAssemblyQualifiedObjects(Assembly assembly)
	{
		assembly.VerifyArgumentIsNotNull("assembly");
		Type[] types = assembly.GetTypes();
		foreach (Type type in types)
		{
			IQualifiedObject target = (IQualifiedObject)BuiltinDataType.FromType(type);
			_embeddedScope.AddQualifiedObject(target);
			MethodInfo[] methods = type.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
			foreach (MethodInfo methodInfo in methods)
			{
				IQualifiedObject target2 = (IQualifiedObject)BuiltinMethodInfo.FromMethodInfo(methodInfo);
				_embeddedScope.AddQualifiedObject(target2);
			}
			ConstructorInfo[] constructors = type.GetConstructors(BindingFlags.Instance | BindingFlags.Public);
			foreach (ConstructorInfo constructorInfo in constructors)
			{
				IQualifiedObject target3 = (IQualifiedObject)BuiltinConstructorInfo.FromConstructorInfo(constructorInfo);
				_embeddedScope.AddQualifiedObject(target3);
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "assembly", Justification = "TODO")]
	public void UnregisterAssemblyQualifiedObjects(Assembly assembly)
	{
	}

	public override bool CheckModel(ValidationContext context)
	{
		context.Assert(Parent == null, "parent must be null");
		foreach (Element child in Children)
		{
			_ = child;
		}
		return base.CheckModel(context);
	}

	internal override ITransactionRecruiter ReleaseUnattachedRecruiter()
	{
		throw new NotImplementedException();
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor.BaseCalling == ElementVisitorBaseCalling.Before)
		{
			base.AcceptVisitor(visitor);
		}
		visitor.VisitRootScope(this);
		if (visitor.BaseCalling == ElementVisitorBaseCalling.After)
		{
			base.AcceptVisitor(visitor);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "1#", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public IEnumerable<IQualifiedObject> Resolve(QualifiedName scopeName, QualifiedName qualifiedName)
	{
		IEnumerable<IQualifiedObject> enumerable = _embeddedScope.Resolve(scopeName, qualifiedName);
		if (!enumerable.Any() && ResolveFailed != null)
		{
			ResolveFailed(this, new ResolveFailedEventArgs(new QualifiedNameRelationship(scopeName, qualifiedName)));
		}
		return enumerable;
	}

	public IEnumerable<IQualifiedDependency> GetDependencySources(IQualifiedObject target)
	{
		return _embeddedScope.GetDependencySources(target);
	}

	public IEnumerable<IQualifiedObject> GetDependencyTargets(IQualifiedDependency source)
	{
		return _embeddedScope.GetDependencyTargets(source);
	}

	public string GetUniqueName(string baseName, Func<string, string> transform, StringComparison comparison)
	{
		return _embeddedScope.GetUniqueName(baseName, transform, comparison);
	}

	void IElementQualifiedScope.AddQualifiedObject(IQualifiedObject qualifiedObject)
	{
		_embeddedScope.AddQualifiedObject(qualifiedObject);
	}

	void IElementQualifiedScope.AddQualifiedDependent(IQualifiedDependent qualifiedDependent)
	{
		_embeddedScope.AddQualifiedDependent(qualifiedDependent);
	}

	void IElementQualifiedScope.RemoveQualifiedObject(IQualifiedObject qualifiedObject)
	{
		_embeddedScope.RemoveQualifiedObject(qualifiedObject);
	}

	void IElementQualifiedScope.RemoveQualifiedDependent(IQualifiedDependent qualifiedDependent)
	{
		_embeddedScope.RemoveQualifiedDependent(qualifiedDependent);
	}

	void IElementQualifiedScope.DetachParentScope()
	{
		_embeddedScope.DetachParentScope();
	}

	void IElementQualifiedScope.AttachParentScope(IElementQualifiedScope parentScope)
	{
		_embeddedScope.AttachParentScope(parentScope);
	}

	void IElementQualifiedScope.ExtractChildScope(IElementQualifiedScope childScope)
	{
		_embeddedScope.ExtractChildScope(childScope);
	}

	void IElementQualifiedScope.MergeChildScope(IElementQualifiedScope childScope)
	{
		_embeddedScope.MergeChildScope(childScope);
	}

	void IElementQualifiedScope.UpdateQualifiedObjectName(IQualifiedObject target, QualifiedName oldName)
	{
		_embeddedScope.UpdateQualifiedObjectName(target, oldName);
	}

	void IElementQualifiedScope.UpdateQualifiedDependencyTargetName(IQualifiedDependency dependency, QualifiedName oldTargetName, bool resolveShouldManagePostTransactionDelegate)
	{
		_embeddedScope.UpdateQualifiedDependencyTargetName(dependency, oldTargetName, resolveShouldManagePostTransactionDelegate);
	}

	void IElementQualifiedScope.NotifyDependencyChanged(DependencyChangedEventArgs e)
	{
		_embeddedScope.NotifyDependencyChanged(e);
	}
}
