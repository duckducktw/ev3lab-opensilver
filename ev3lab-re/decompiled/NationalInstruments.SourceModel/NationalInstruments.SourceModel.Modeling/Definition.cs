using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Modeling;

public abstract class Definition : Content, IElementQualifiedScope, IQualifiedScope, IQualifiedObject
{
	private readonly EmbeddedNestedQualifiedScope _embeddedScope;

	public string OverridingModelDefinitionType { get; set; }

	public string DocumentTypeIdentifier
	{
		get
		{
			Type type = GetType();
			ModelDefinitionTypeAttribute[] attributesForType = ReflectionHelpers.GetAttributesForType<ModelDefinitionTypeAttribute>(type);
			if (attributesForType.Length != 1)
			{
				ExportDefinitionAttribute[] attributesForType2 = ReflectionHelpers.GetAttributesForType<ExportDefinitionAttribute>(type);
				if (attributesForType2.Length != 1)
				{
					return type.FullName;
				}
				return attributesForType2[0].ModelDefinitionType;
			}
			return attributesForType[0].ModelDefinitionType;
		}
	}

	public QualifiedName Name
	{
		get
		{
			return _embeddedScope.Name;
		}
		set
		{
			_embeddedScope.Name = value;
		}
	}

	public IQualifiedScope ParentScope => _embeddedScope.ParentScope;

	public bool Partial
	{
		get
		{
			return _embeddedScope.Partial;
		}
		set
		{
			_embeddedScope.Partial = value;
		}
	}

	public IEnumerable<IQualifiedScope> ChildScopes => _embeddedScope.ChildScopes;

	public virtual IEnumerable<IQualifiedObject> QualifiedObjects => _embeddedScope.QualifiedObjects;

	public IEnumerable<IQualifiedDependency> QualifiedDependencies => _embeddedScope.QualifiedDependencies;

	public IEnumerable<IQualifiedObject> AllQualifiedObjects => _embeddedScope.AllQualifiedObjects;

	public IEnumerable<IQualifiedDependency> AllQualifiedDependencies => _embeddedScope.AllQualifiedDependencies;

	public IEnumerable<QualifiedRelationship> AllRelationships => _embeddedScope.AllRelationships;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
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

	protected Definition()
	{
		_embeddedScope = new EmbeddedNestedQualifiedScope(this);
		_embeddedScope.Name = new QualifiedName("Default");
	}

	public override bool CheckModel(ValidationContext context)
	{
		context.Assert(Parent == null || Parent is Namespace || Parent is SourceFile || Parent is MergeScript, "invalid parent");
		context.Assert(_embeddedScope.Name != null, "qualified name cannot be null");
		context.Assert(!string.IsNullOrEmpty(_embeddedScope.Name.Head), "qualified name must have at least one part");
		return base.CheckModel(context);
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor.BaseCalling == ElementVisitorBaseCalling.Before)
		{
			base.AcceptVisitor(visitor);
		}
		visitor.VisitDefinition(this);
		if (visitor.BaseCalling == ElementVisitorBaseCalling.After)
		{
			base.AcceptVisitor(visitor);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "1#", Justification = "TODO")]
	public virtual IEnumerable<IQualifiedObject> Resolve(QualifiedName scopeName, QualifiedName qualifiedName)
	{
		return _embeddedScope.Resolve(scopeName, qualifiedName);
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

	public string GetUniqueNameAvoidingReservedNames(string baseName, Func<string, string> transform, StringComparison comparison, IEnumerable<QualifiedName> reservedNames)
	{
		return _embeddedScope.GetUniqueNameAvoidingReservedNames(baseName, transform, comparison, reservedNames);
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void AddQualifiedObject(IQualifiedObject qobject)
	{
		_embeddedScope.AddQualifiedObject(qobject);
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void RemoveQualifiedObject(IQualifiedObject qobject)
	{
		_embeddedScope.RemoveQualifiedObject(qobject);
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void AddQualifiedDependent(IQualifiedDependent dependent)
	{
		_embeddedScope.AddQualifiedDependent(dependent);
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void RemoveQualifiedDependent(IQualifiedDependent dependent)
	{
		_embeddedScope.RemoveQualifiedDependent(dependent);
	}

	public void DetachParentScope()
	{
		_embeddedScope.DetachParentScope();
	}

	public void AttachParentScope(IElementQualifiedScope parentScope)
	{
		_embeddedScope.AttachParentScope(parentScope);
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void ExtractChildScope(IElementQualifiedScope scope)
	{
		_embeddedScope.ExtractChildScope(scope);
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void MergeChildScope(IElementQualifiedScope scope)
	{
		_embeddedScope.MergeChildScope(scope);
	}

	public void UpdateQualifiedObjectName(IQualifiedObject target, QualifiedName oldName)
	{
		_embeddedScope.UpdateQualifiedObjectName(target, oldName);
	}

	public void UpdateQualifiedDependencyTargetName(IQualifiedDependency dependency, QualifiedName oldTargetName, bool resolveShouldManagePostTransactionDelegate)
	{
		_embeddedScope.UpdateQualifiedDependencyTargetName(dependency, oldTargetName, resolveShouldManagePostTransactionDelegate);
	}

	public void NotifyDependencyChanged(DependencyChangedEventArgs e)
	{
		_embeddedScope.NotifyDependencyChanged(e);
	}
}
