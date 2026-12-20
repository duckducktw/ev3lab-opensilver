using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows.Threading;
using NationalInstruments.SourceModel.Common;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;
using NationalInstruments.SourceModel.Resources;

namespace NationalInstruments.SourceModel.Envoys;

[PartCreationPolicy(CreationPolicy.NonShared)]
[Export(typeof(TargetEnvoy))]
public sealed class TargetEnvoy : DefinitionReference
{
	private RootScope _rootScope;

	private List<string> _targetedAddKeywords;

	private List<string> _targetedRemoveKeywords;

	[Import(AllowDefault = true)]
	public IApplicationFeatureSet FeatureSet { get; set; }

	[Import(AllowDefault = true)]
	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public IEnumerable<Lazy<IProjectInitialization>> ProjectInitializers { get; set; }

	public override SourceFile ReferencedFile => Project.File;

	public override RootScope RootScope => _rootScope;

	public TargetEnvoy()
	{
		Name = new QualifiedName(NationalInstruments.SourceModel.Resources.TargetEnvoy.DefaultName);
	}

	public override bool Validate(ValidationContext context)
	{
		if (context.State == ValidationState.PostParse)
		{
			Namespace obj = File.Namespaces.Where((Namespace n) => n.Name == Name).FirstOrDefault();
			if (obj != null)
			{
				UpdateDefinition(obj.Definitions[0]);
			}
			else
			{
				InitializeNew("DefaultTarget", string.Empty, Name);
			}
		}
		return base.Validate(context);
	}

	internal override void AddEnvoyKeywords()
	{
		base.AddEnvoyKeywords();
		AddBindingKeywords("ScopingEnvoy", immediate: false);
	}

	internal override void InitializationComplete()
	{
		base.InitializationComplete();
		((Namespace)Definition.Parent).Name = Name;
		Definition.Name = Name;
		if (FeatureSet != null)
		{
			FeatureSet.InitializeTarget(this);
		}
		if (ProjectInitializers == null)
		{
			return;
		}
		foreach (Lazy<IProjectInitialization> projectInitializer in ProjectInitializers)
		{
			projectInitializer.Value.InitializeTarget(this);
		}
	}

	internal Envoy FindChildItem(QualifiedName name, IParentChildCollection<Element> children)
	{
		Envoy envoy = children.Where((Element c) => c is Envoy && ((Envoy)c).Name == name).FirstOrDefault() as Envoy;
		if (envoy == null)
		{
			foreach (Envoy item in children.OfType<Envoy>())
			{
				envoy = FindChildItem(name, item.Children);
				if (envoy != null)
				{
					return envoy;
				}
			}
		}
		return envoy;
	}

	public void BeginLoad(QualifiedName qualifiedName, Action<SourceFile, Exception> loadComplete, Dispatcher dispatcher)
	{
		QualifiedName remainingTail = null;
		List<string> list = new List<string>();
		TargetEnvoy target = Target;
		while (target != null)
		{
			list.Insert(0, target.Name.ToString());
		}
		list.Insert(0, "Project");
		list.Insert(0, string.Empty);
		if (!qualifiedName.TryTrim(new QualifiedName(list), out remainingTail))
		{
			remainingTail = qualifiedName;
		}
		Envoy envoy = FindChildItem(remainingTail, Children);
		if (envoy != null)
		{
			envoy.BeginLoad(loadComplete, dispatcher);
		}
		else if (Target != null)
		{
			Target.BeginLoad(remainingTail, loadComplete, dispatcher);
		}
		else
		{
			loadComplete?.Invoke(null, null);
		}
	}

	public override void OnImportsSatisfied()
	{
		_rootScope = Host.CreateInstance<RootScope>();
		_rootScope.ResolveFailed += ResolveFailedHandler;
	}

	internal string FilterKeyword(string keyword)
	{
		IEnumerable<ITargetedEnvoyInitialization> enumerable = QueryService<ITargetedEnvoyInitialization>();
		foreach (ITargetedEnvoyInitialization item in enumerable)
		{
			keyword = item.FilterTargetedBindingKeyword(keyword);
		}
		return keyword;
	}

	internal void AddTargetedKeywords(Envoy item)
	{
		if (_targetedAddKeywords == null)
		{
			_targetedAddKeywords = new List<string>();
			_targetedRemoveKeywords = new List<string>();
			Lazy<Definition, IModelDefinitionMetadataView> lazy = AvailableModelDefinitions.Where((Lazy<Definition, IModelDefinitionMetadataView> current) => string.Equals(current.Metadata.ModelDefinitionType, DocumentTypeIdentifier)).FirstOrDefault();
			if (lazy != null && lazy.Metadata.StaticTargetedKeywords != null)
			{
				UpdateTargetedKeywords(lazy.Metadata.StaticTargetedKeywords, null);
			}
		}
		item.UpdateBindingKeywords(_targetedAddKeywords, _targetedRemoveKeywords, immediate: true);
	}

	internal void UpdateTargetedKeywords(IEnumerable<string> addKeywords, IEnumerable<string> removeKeywords)
	{
		if (addKeywords != null)
		{
			foreach (string addKeyword in addKeywords)
			{
				string[] array = addKeyword.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
				if (array == null || array.Count() <= 0)
				{
					continue;
				}
				string[] array2 = array;
				foreach (string item in array2)
				{
					if (!_targetedAddKeywords.Contains(item))
					{
						_targetedAddKeywords.Add(item);
					}
				}
			}
		}
		if (removeKeywords == null)
		{
			return;
		}
		foreach (string removeKeyword in removeKeywords)
		{
			string[] array3 = removeKeyword.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
			if (array3 == null || array3.Count() <= 0)
			{
				continue;
			}
			string[] array4 = array3;
			foreach (string item2 in array4)
			{
				if (!_targetedRemoveKeywords.Contains(item2))
				{
					_targetedRemoveKeywords.Add(item2);
				}
			}
		}
	}

	private void ResolveFailedHandler(object sender, ResolveFailedEventArgs args)
	{
		IEnumerable<EmbeddedProjectReference> enumerable = Children.OfType<EmbeddedProjectReference>();
		bool flag = false;
		foreach (EmbeddedProjectReference item in enumerable)
		{
			IEnumerable<ILoaderDefinitionService> enumerable2 = item.QueryService<ILoaderDefinitionService>();
			foreach (ILoaderDefinitionService item2 in enumerable2)
			{
				DefinitionReference definitionReference = item2.TryLoadComponent(args.Relation.Target);
				if (definitionReference != null)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				break;
			}
		}
	}

	public void ChangeTargetedKeywords(IEnumerable<string> addKeywords, IEnumerable<string> removeKeywords)
	{
		UpdateTargetedKeywords(addKeywords, removeKeywords);
		GetDescendantsDepthFirst(null).OfType<Envoy>().ForEach((Envoy child) =>
		{
			child.UpdateBindingKeywords(_targetedAddKeywords, _targetedRemoveKeywords, immediate: false);
		});
	}
}
