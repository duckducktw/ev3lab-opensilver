using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;
using NationalInstruments.SourceModel.Resources;

namespace NationalInstruments.SourceModel.Envoys;

public abstract class DefinitionReference : Envoy
{
	private Definition _definition;

	private string _overridingModelDefinitionType;

	[ImportMany(RequiredCreationPolicy = CreationPolicy.NonShared)]
	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public IEnumerable<Lazy<Definition, IModelDefinitionMetadataView>> AvailableModelDefinitions { get; set; }

	public abstract SourceFile ReferencedFile { get; }

	public override Definition Definition => _definition;

	public override string OverridingModelDefinitionType => _overridingModelDefinitionType;

	internal DefinitionReference()
	{
	}

	internal void SetOverridingModelDefinitionType(string overridingModelDefinitionType)
	{
		_overridingModelDefinitionType = overridingModelDefinitionType;
	}

	protected void UpdateDefinition(Definition definition)
	{
		_definition = definition;
		_overridingModelDefinitionType = _definition.OverridingModelDefinitionType;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	internal Definition InitializeNew(string modelDefinitionType, string editorID, QualifiedName name)
	{
		if (!string.IsNullOrEmpty(editorID))
		{
			AddBindingKeywords(editorID, immediate: true);
		}
		if (Target != null)
		{
			Target.AddTargetedKeywords(this);
		}
		ITransactionManager transactionManager = ReferencedFile.TransactionManager;
		if (ReferencedFile == Project.File)
		{
			transactionManager = null;
		}
		using (IActiveTransaction transaction = transactionManager.CheckNullBeginTransaction("Initialize New Source File", TransactionPurpose.NonUser))
		{
			bool flag = true;
			List<IInitializeProjectItem> initializersUsed = new List<IInitializeProjectItem>();
			IList<string> addKeywords = new List<string>();
			IList<string> removeKeywords = new List<string>();
			AddEnvoyKeywords();
			while (flag)
			{
				flag = false;
				DocumentTypeIdentifier = modelDefinitionType;
				IEnumerable<IInitializeProjectItem> enumerable = from service in QueryService<IInitializeProjectItem>()
					where !initializersUsed.Contains(service)
					select service;
				InitializeProjectItemResult initializeProjectItemResult = InitializeProjectItemResult.DoDefaultInitialization;
				if (enumerable != null && enumerable.Count() > 0)
				{
					initializeProjectItemResult = InitializeProjectItemResult.Complete;
					foreach (IInitializeProjectItem item in enumerable)
					{
						Project.DoInitialInitialization(modelDefinitionType, item);
						string replacementModelDefinitionType = string.Empty;
						InitializeProjectItemResult initializeProjectItemResult2 = item.InitializeItem(ref replacementModelDefinitionType, ref addKeywords, ref removeKeywords);
						initializersUsed.Add(item);
						if (initializeProjectItemResult2 != InitializeProjectItemResult.Complete)
						{
							initializeProjectItemResult = initializeProjectItemResult2;
						}
						if (!string.IsNullOrEmpty(replacementModelDefinitionType))
						{
							editorID = modelDefinitionType;
							modelDefinitionType = replacementModelDefinitionType;
							AddBindingKeywords(editorID, immediate: false);
							flag = true;
							break;
						}
					}
				}
				if (flag)
				{
					continue;
				}
				if (initializeProjectItemResult == InitializeProjectItemResult.DoDefaultInitialization)
				{
					Lazy<Definition, IModelDefinitionMetadataView> lazy = AvailableModelDefinitions.Where((Lazy<Definition, IModelDefinitionMetadataView> lazy2) => string.Equals(lazy2.Metadata.ModelDefinitionType, DocumentTypeIdentifier)).FirstOrDefault();
					if (lazy != null)
					{
						_definition = lazy.Value;
						Namespace obj = new Namespace();
						obj.Name = Project.Name;
						obj.Definitions.Add(_definition);
						ReferencedFile.Namespaces.Add(obj);
						if (lazy.Metadata.StaticBindingKeywords != null)
						{
							foreach (string staticBindingKeyword in lazy.Metadata.StaticBindingKeywords)
							{
								AddBindingKeywords(staticBindingKeyword, immediate: false);
							}
						}
					}
				}
				UpdateBindingKeywords(addKeywords, removeKeywords, immediate: false);
				PrepImmediateServices();
				if (!string.IsNullOrEmpty(editorID))
				{
					_overridingModelDefinitionType = editorID;
					ReferencedFile.MainDefinition.OverridingModelDefinitionType = editorID;
				}
			}
			if (name != null && name != Name)
			{
				Name = new QualifiedName(Project.GetUniqueStorageName(name.ToString()));
			}
			if (Name == null || string.IsNullOrEmpty(Name.ToString()))
			{
				Name = new QualifiedName(Project.GetUniqueStorageName(FileStorageManager.UntitledDocument));
			}
			foreach (IInitializeProjectItem item2 in initializersUsed)
			{
				item2.FinalizeInitialization();
			}
			transaction.CheckNullCommit();
		}
		ReferencedFile.TransactionManager.DiscardAllTransactions();
		InitializationComplete();
		return _definition;
	}

	internal override void AddEnvoyKeywords()
	{
		base.AddEnvoyKeywords();
		AddBindingKeywords("DefinitionReference", immediate: false);
	}

	internal virtual void InitializationComplete()
	{
	}
}
