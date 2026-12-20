using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Common;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;
using NationalInstruments.SourceModel.Resources;

namespace NationalInstruments.SourceModel.Envoys;

[ModelDefinitionType("NationalInstruments.SourceModel.Envoys.Project")]
[Todo("steveno", "Could we be using IDocumentType here???")]
public sealed class Project : Definition, IModel, IDisposable, IPartImportsSatisfiedNotification
{
	public const string LoadsPendingPropertyName = "LoadsPending";

	public static readonly string FileExtension = ".lvprojx";

	public static readonly string DefaultFileNamePattern = NationalInstruments.SourceModel.Resources.Project.DisplayName.MakeFilenameFilter(FileExtension);

	public static readonly string SingleFileProjectZipExtension = ".zip";

	public static readonly string DefaultSingleFileZipFileNamePattern = NationalInstruments.SourceModel.Resources.Project.SingleFileProjectDisplayName.MakeFilenameFilter(SingleFileProjectZipExtension);

	public static readonly string UntitledProjectName = NationalInstruments.SourceModel.Resources.Project.UntitledProject;

	private string _storagePath;

	private IStorageManager _storageManager;

	private TypeFilteredCollection<Envoy, Element> _projectItems;

	private TargetEnvoy _defaultTarget;

	private int _nonStorageManagerPendingLoadCount;

	private bool _disposed;

	private Dictionary<string, HashSet<IInitializeProjectItem>> _didProjectInitialization = new Dictionary<string, HashSet<IInitializeProjectItem>>();

	[Import]
	public ICompositionHost Host { get; set; }

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	[ImportMany]
	public IEnumerable<Lazy<IProjectServiceInitialization, IProjectServiceMetadataView>> ProjectServiceFactories { get; set; }

	public bool IsClosed { get; set; }

	public bool LoadsPending
	{
		get
		{
			if (StorageManager != null && StorageManager.OpenReadStreamQueueCount > 0)
			{
				return true;
			}
			return _nonStorageManagerPendingLoadCount > 0;
		}
	}

	public IParentChildCollection<Envoy> ProjectItems => _projectItems;

	public TargetEnvoy DefaultTarget
	{
		get
		{
			return _defaultTarget;
		}
		set
		{
			_defaultTarget = value;
		}
	}

	public string StoragePath
	{
		get
		{
			return _storagePath;
		}
		set
		{
			string storagePath = _storagePath;
			if (_storageManager != null)
			{
				_storagePath = string.Empty;
				_storagePath = StorageManager.MakeFullStoragePath(value);
			}
			else
			{
				_storagePath = value;
			}
			TransactionRecruiter.EnlistPropertyItem(this, "StoragePath", storagePath, value, (string v, TransactionItemCallbackReason _) =>
			{
				_storagePath = v;
			}, TransactionHints.None);
		}
	}

	public IStorageManager StorageManager => _storageManager;

	public string ModelName => "Project";

	public IWiringBehavior DefaultWiringBehavior => null;

	public IList<ModelBatchRule> ModelBatchRules
	{
		get
		{
			List<ModelBatchRule> list = new List<ModelBatchRule>();
			list.Add(new SourceFileReferenceBatchRule());
			list.Add(new TargetEnvoyBatchRule());
			list.Add(new EmbeddedProjectReferenceBatchRule());
			return list;
		}
	}

	public static string GetFileNamePattern(ICompositionHost host)
	{
		IApplicationFeatureSet exportedValueOrDefault = host.GetExportedValueOrDefault<IApplicationFeatureSet>();
		if (exportedValueOrDefault != null)
		{
			return exportedValueOrDefault.ProjectFileNamePattern;
		}
		return DefaultFileNamePattern;
	}

	public static string GetSingleFileZipFileNamePattern(ICompositionHost host)
	{
		IApplicationFeatureSet exportedValueOrDefault = host.GetExportedValueOrDefault<IApplicationFeatureSet>();
		if (exportedValueOrDefault != null)
		{
			return exportedValueOrDefault.SingleFileZipProjectFileNamePattern;
		}
		return DefaultSingleFileZipFileNamePattern;
	}

	public static SourceFile CreateNewProject(ICompositionHost host, IStorageType storageType)
	{
		SourceFile sourceFile = host.CreateInstance<SourceFile>();
		sourceFile.TransactionManager.DiscardTransactionsOnCommit = true;
		using IActiveTransaction activeTransaction = sourceFile.TransactionManager.BeginTransaction(string.Empty, TransactionPurpose.NonUser);
		Project project = host.CreateInstance<Project>();
		using (IActiveTransaction activeTransaction2 = sourceFile.TransactionManager.BeginTransaction(string.Empty, TransactionPurpose.NonUser))
		{
			if (storageType != null)
			{
				IStorageManager storageManager = storageType.CreateStorageManager();
				storageManager.Initialize(project);
				project.UpdateStorageManager(storageManager, migrateProjectItems: false);
			}
			sourceFile.Namespaces.Add(new Namespace());
			sourceFile.Namespaces[0].Definitions.Add(project);
			activeTransaction2.Commit();
		}
		using (IActiveTransaction activeTransaction3 = sourceFile.TransactionManager.BeginTransaction(string.Empty, TransactionPurpose.NonUser))
		{
			host.GetExportedValueOrDefault<IApplicationFeatureSet>()?.InitializeProject(project);
			if (project.DefaultTarget == null)
			{
				project.CreateDefaultTarget(forParsing: false);
			}
			IEnumerable<Lazy<IProjectInitialization>> exports = host.CompositionContainer.GetExports<IProjectInitialization>();
			foreach (Lazy<IProjectInitialization> item in exports)
			{
				item.Value.OnProjectCreated(project);
			}
			activeTransaction3.Commit();
		}
		activeTransaction.Commit();
		return sourceFile;
	}

	public Project()
	{
		_projectItems = new TypeFilteredCollection<Envoy, Element>(Children);
		_storagePath = string.Empty;
		Name = new QualifiedName("Project");
	}

	public void NotifyNonStorageManagerLoadPending()
	{
		bool loadsPending = LoadsPending;
		_nonStorageManagerPendingLoadCount++;
		if (!loadsPending)
		{
			OnPropertyChanged("LoadsPending");
		}
	}

	public void NotifyNonStorageManagerLoadDone()
	{
		_nonStorageManagerPendingLoadCount--;
		if (!LoadsPending)
		{
			OnPropertyChanged("LoadsPending");
		}
	}

	public string GetUniqueStorageName(string name)
	{
		return GetUniqueStorageNameAvoidingReservedNames(name, null);
	}

	public string GetUniqueStorageNameAvoidingReservedNames(string name, IEnumerable<string> reservedNames)
	{
		Func<string, string> func = null;
		string extension = string.Empty;
		int num = name.LastIndexOf('.');
		if (num > -1)
		{
			extension = name.Substring(num);
			name = name.Substring(0, num);
			func = (string s) => s + extension;
		}
		IEnumerable<QualifiedName> reservedNames2 = reservedNames?.Select((string t) => new QualifiedName(t));
		name = GetUniqueNameAvoidingReservedNames(name, func, StringComparison.OrdinalIgnoreCase, reservedNames2);
		if (func != null)
		{
			name = func(name);
		}
		return name;
	}

	public AssemblyReference AddReference(string referenceName, string referencePath)
	{
		if (DefaultTarget == null)
		{
			CreateDefaultTarget(forParsing: false);
		}
		AssemblyReference assemblyReference = (from current in DefaultTarget.GetDescendantsDepthFirst(null).OfType<AssemblyReference>()
			where current.Matches(referenceName, referencePath)
			select current).FirstOrDefault();
		if (assemblyReference != null)
		{
			return assemblyReference;
		}
		AssemblyReference assemblyReference2 = Host.CreateInstance<AssemblyReference>();
		DefaultTarget.Children.Add(assemblyReference2);
		assemblyReference2.Initialize(referenceName, referencePath);
		return assemblyReference2;
	}

	public void UpdateStorageManager(IStorageManager storageManager, bool migrateProjectItems)
	{
		if (migrateProjectItems)
		{
			foreach (Envoy item in GetDescendantsDepthFirst(null).OfType<Envoy>())
			{
				item.StorageManagerChanging(storageManager);
			}
		}
		IStorageManager storageManager2 = _storageManager;
		if (storageManager2 != null)
		{
			storageManager2.PropertyChanged -= StorageManager_PropertyChanged;
		}
		_storageManager = storageManager;
		TransactionRecruiter.EnlistPropertyItem(this, "StorageManager", storageManager2, storageManager, (IStorageManager v, TransactionItemCallbackReason _) =>
		{
			_storageManager = v;
		}, TransactionHints.None);
		TransactionRecruiter.EnlistPropertyChanged(this, "LoadsPending");
		if (_storageManager != null)
		{
			_storageManager.PropertyChanged += StorageManager_PropertyChanged;
			string storagePath = _storagePath;
			_storagePath = string.Empty;
			_storagePath = StorageManager.MakeFullStoragePath(storagePath);
		}
	}

	private void StorageManager_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "OpenReadStreamQueueCount")
		{
			OnPropertyChanged("LoadsPending");
		}
	}

	public AssemblyReference FindProjectReference(Assembly assembly)
	{
		return (from child in GetDescendantsDepthFirst(null).OfType<AssemblyReference>()
			where (object)child.Assembly == assembly
			select child).FirstOrDefault();
	}

	public IModelGenerator CreateGenerator()
	{
		return new ProjectGenerator();
	}

	public void Dispose()
	{
		if (!_disposed)
		{
			_disposed = true;
			Dispose(disposing: true);
		}
		GC.SuppressFinalize(this);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "disposing", Justification = "TODO")]
	private void Dispose(bool disposing)
	{
		foreach (Element child in Children)
		{
			if (child is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		if (_storageManager is IDisposable)
		{
			((IDisposable)_storageManager).Dispose();
		}
		_storageManager = null;
		IsClosed = true;
	}

	internal void DoInitialInitialization(string modelDefinitionType, IInitializeProjectItem initializer)
	{
		if (!_didProjectInitialization.ContainsKey(modelDefinitionType) || !_didProjectInitialization[modelDefinitionType].Contains(initializer))
		{
			if (!_didProjectInitialization.ContainsKey(modelDefinitionType))
			{
				_didProjectInitialization.Add(modelDefinitionType, new HashSet<IInitializeProjectItem>());
			}
			_didProjectInitialization[modelDefinitionType].Add(initializer);
			initializer.InitializeProject();
		}
	}

	public void OnImportsSatisfied()
	{
		Children.Add(Host.CreateInstance<ProjectSettings>());
	}

	internal TargetEnvoy CreateDefaultTarget(bool forParsing)
	{
		if (forParsing)
		{
			TargetEnvoy targetEnvoy = Host.CreateInstance<TargetEnvoy>();
			Children.Add(targetEnvoy);
			_defaultTarget = targetEnvoy;
		}
		else
		{
			_defaultTarget = this.AddNewTarget("DefaultTarget");
		}
		return _defaultTarget;
	}
}
