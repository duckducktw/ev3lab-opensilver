using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows.Threading;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Envoys;

public abstract class Envoy : Content, IQualifiedObject, IPartImportsSatisfiedNotification
{
	private enum BindToServiceResult
	{
		DontBind,
		BindAsPrimary,
		BindAsSecondary
	}

	private readonly EmbeddedQualifiedObject _nameHelper;

	private TypeFilteredCollection<Envoy, Element> _projectItems;

	private Dictionary<IProjectServiceMetadataView, IProjectService> _activeServices = new Dictionary<IProjectServiceMetadataView, IProjectService>();

	private List<IProjectService> _orderedServices = new List<IProjectService>();

	private List<Lazy<IProjectServiceInitialization, IProjectServiceMetadataView>> _possibleServiceFactories;

	private List<string> _bindingKeywords = new List<string>();

	private bool _didImmediateServicePrep;

	private bool _preppingServices;

	[Import]
	public ICompositionHost Host { get; set; }

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	[ImportMany(RequiredCreationPolicy = CreationPolicy.NonShared)]
	public IEnumerable<Lazy<IProjectService, IProjectServiceMetadataView>> ExportedProjectServices { get; set; }

	public IParentChildCollection<Envoy> ProjectItems => _projectItems;

	public TargetEnvoy Target => GetFirstAncestorOfType<TargetEnvoy>();

	public virtual RootScope RootScope => Target?.RootScope;

	public string DocumentTypeIdentifier { get; internal set; }

	public virtual string OverridingModelDefinitionType => string.Empty;

	public IEnumerable<string> BindingKeywords => _bindingKeywords;

	public Project Project
	{
		get
		{
			Element parent = Parent;
			Project project = parent as Project;
			while (project == null && parent != null)
			{
				parent = parent.Parent;
				project = parent as Project;
			}
			return project;
		}
	}

	public QualifiedName DefaultQualifiedName
	{
		get
		{
			if (Definition != null)
			{
				return Definition.MakeAbsoluteQualifiedName();
			}
			return null;
		}
	}

	public abstract Definition Definition { get; }

	public bool IsDeleted { get; set; }

	public IEnumerable<IProjectService> ActiveServices => _orderedServices;

	protected EmbeddedQualifiedObject NameHelper => _nameHelper;

	public QualifiedName Name
	{
		get
		{
			return NameHelper.Name;
		}
		set
		{
			NameHelper.Name = value;
		}
	}

	public IQualifiedScope ParentScope => NameHelper.ParentScope;

	internal Envoy()
	{
		IsDeleted = false;
		_projectItems = new TypeFilteredCollection<Envoy, Element>(Children);
		_nameHelper = new EmbeddedQualifiedObject(this);
	}

	public static Envoy GetProjectItem(Element element)
	{
		Envoy envoy = element as Envoy;
		SourceFile file = element.File;
		if (envoy == null && file != null)
		{
			envoy = file.Envoy;
		}
		return envoy;
	}

	internal void AddBindingKeywords(string keywords, bool immediate)
	{
		UpdateBindingKeywords(new List<string> { keywords }, null, immediate);
	}

	internal virtual void AddEnvoyKeywords()
	{
		AddBindingKeywords("Envoy", immediate: false);
	}

	internal void UpdateBindingKeywords(IEnumerable<string> addKeywords, IEnumerable<string> removeKeywords, bool immediate)
	{
		bool flag = false;
		List<string> list = new List<string>(_bindingKeywords);
		if (addKeywords != null)
		{
			List<string> list2 = new List<string>();
			foreach (string addKeyword in addKeywords)
			{
				string[] array = addKeyword.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
				if (array != null && array.Count() > 0)
				{
					list2.AddRange(array);
				}
			}
			foreach (string item in list2)
			{
				if (!_bindingKeywords.Contains(item))
				{
					list.Add(item);
					flag = true;
				}
			}
		}
		if (removeKeywords != null)
		{
			List<string> list3 = new List<string>();
			foreach (string removeKeyword in removeKeywords)
			{
				string[] array2 = removeKeyword.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
				if (array2 != null && array2.Count() > 0)
				{
					list3.AddRange(array2);
				}
			}
			foreach (string item2 in list3)
			{
				if (_bindingKeywords.Contains(item2))
				{
					list.Remove(item2);
					flag = true;
				}
			}
		}
		if (!flag)
		{
			return;
		}
		_possibleServiceFactories = null;
		_bindingKeywords = list;
		if (TransactionRecruiter != null)
		{
			TransactionRecruiter.EnlistPropertyItem(this, "BindingKeywords", new List<string>(_bindingKeywords), list, (List<string> k, TransactionItemCallbackReason r) =>
			{
				_bindingKeywords = k;
			}, TransactionHints.Semantic);
		}
		if (immediate && _didImmediateServicePrep)
		{
			PrepImmediateServices();
		}
	}

	public void ChangeBindingKeywords(IEnumerable<string> addKeywords, IEnumerable<string> removeKeywords)
	{
		ClearServices();
		UpdateBindingKeywords(addKeywords, removeKeywords, immediate: false);
	}

	public override void OnPropertyChanged(string propertyName)
	{
		if (propertyName == "BindingKeywords" && _possibleServiceFactories == null)
		{
			PrepImmediateServices();
		}
		base.OnPropertyChanged(propertyName);
	}

	public virtual void RemoveFromProject()
	{
		if (Project != null)
		{
			using (IActiveTransaction activeTransaction = ((Project.TransactionManager.ShouldBeginTransaction() == BeginTransactionState.ShouldBeginTransaction) ? Project.TransactionManager.BeginTransaction("Remove Project Item", TransactionPurpose.User) : null))
			{
				Delete();
				activeTransaction?.Commit();
			}
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "Don't agree")]
	public IEnumerable<T> QueryService<T>()
	{
		PrepServices(typeof(T));
		return ActiveServices.OfType<T>().ToList();
	}

	public IEnumerable<T> QueryInheritedService<T>()
	{
		foreach (T item in QueryService<T>())
		{
			yield return item;
		}
		if (!(Parent is Envoy parentItem))
		{
			yield break;
		}
		IEnumerable<T> inherited = parentItem.QueryInheritedService<T>();
		foreach (T item2 in inherited)
		{
			yield return item2;
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "Don't agree")]
	public IEnumerable<T> FindParentService<T>()
	{
		return (from parent in GetAncestors().OfType<Envoy>()
			let service = parent.QueryService<T>()
			where service != null
			select service).FirstOrDefault();
	}

	protected override void OnDeleting()
	{
		base.OnDeleting();
		if (Project.StorageManager != null && !(this is SourceFileReference))
		{
			Project.StorageManager.DeleteProjectItem(this, null, null);
		}
		ClearServices();
		Element[] array = Children.ToArray();
		foreach (Element element in array)
		{
			element.Delete();
		}
	}

	protected void ClearServices()
	{
		_orderedServices.ForEach((IProjectService s) =>
		{
			s.Detach();
		});
		_activeServices.Clear();
		_orderedServices.Clear();
		_possibleServiceFactories = null;
		_didImmediateServicePrep = false;
	}

	protected void PrepServices(Type interfaceType)
	{
		if (Project == null)
		{
			throw new InvalidOperationException("Cannot prep project services when not attached to project");
		}
		if (_preppingServices)
		{
			return;
		}
		_preppingServices = true;
		IntializePossibleServices();
		string fullName = interfaceType.FullName;
		Lazy<IProjectServiceInitialization, IProjectServiceMetadataView>[] array = _possibleServiceFactories.ToArray();
		foreach (Lazy<IProjectServiceInitialization, IProjectServiceMetadataView> lazy in array)
		{
			if (!_activeServices.ContainsKey(lazy.Metadata))
			{
				CheckAddService(fullName, lazy);
			}
		}
		foreach (Lazy<IProjectService, IProjectServiceMetadataView> exportedProjectService in ExportedProjectServices)
		{
			if (!_activeServices.ContainsKey(exportedProjectService.Metadata))
			{
				CheckAddService(fullName, exportedProjectService);
			}
		}
		_preppingServices = false;
		if (_possibleServiceFactories == null)
		{
			PrepImmediateServices();
			PrepServices(interfaceType);
		}
	}

	protected void PrepImmediateServices()
	{
		if (Project == null)
		{
			throw new InvalidOperationException("Cannot prep project services when not attached to project");
		}
		if (_preppingServices)
		{
			return;
		}
		_preppingServices = true;
		_didImmediateServicePrep = true;
		IntializePossibleServices();
		Lazy<IProjectServiceInitialization, IProjectServiceMetadataView>[] array = _possibleServiceFactories.ToArray();
		foreach (Lazy<IProjectServiceInitialization, IProjectServiceMetadataView> lazy in array)
		{
			if (!_activeServices.ContainsKey(lazy.Metadata) && lazy.Metadata.ImmediateBind)
			{
				CheckAddService(string.Empty, lazy);
			}
		}
		foreach (Lazy<IProjectService, IProjectServiceMetadataView> exportedProjectService in ExportedProjectServices)
		{
			if (!_activeServices.ContainsKey(exportedProjectService.Metadata) && exportedProjectService.Metadata.ImmediateBind)
			{
				CheckAddService(string.Empty, exportedProjectService);
			}
		}
		_preppingServices = false;
		if (_possibleServiceFactories == null)
		{
			PrepImmediateServices();
		}
	}

	private void CheckAddService(string lookupString, Lazy<IProjectService, IProjectServiceMetadataView> service)
	{
		if (service.Metadata.ProvidedInterface == null)
		{
			return;
		}
		foreach (string item in service.Metadata.ProvidedInterface)
		{
			BindToServiceResult bindToServiceResult = BindToServiceResult.DontBind;
			if ((string.IsNullOrEmpty(lookupString) || item == lookupString) && (bindToServiceResult = ShouldBindService(service.Metadata)) != BindToServiceResult.DontBind)
			{
				AddService(service, bindToServiceResult);
				break;
			}
		}
	}

	private void CheckAddService(string lookupString, Lazy<IProjectServiceInitialization, IProjectServiceMetadataView> serviceType)
	{
		if (serviceType.Metadata.ProvidedInterface == null)
		{
			return;
		}
		foreach (string item in serviceType.Metadata.ProvidedInterface)
		{
			BindToServiceResult bindToServiceResult = BindToServiceResult.DontBind;
			if ((string.IsNullOrEmpty(lookupString) || item == lookupString) && (bindToServiceResult = ShouldBindService(serviceType.Metadata)) != BindToServiceResult.DontBind)
			{
				AddService(serviceType, bindToServiceResult);
				break;
			}
		}
	}

	private void AddService(Lazy<IProjectService, IProjectServiceMetadataView> service, BindToServiceResult bindResult)
	{
		if (service.Value != null)
		{
			service.Value.Attach(this);
			if (bindResult == BindToServiceResult.BindAsPrimary)
			{
				_orderedServices.Insert(0, service.Value);
			}
			else
			{
				_orderedServices.Add(service.Value);
			}
			_activeServices.Add(service.Metadata, service.Value);
		}
	}

	private void AddService(Lazy<IProjectServiceInitialization, IProjectServiceMetadataView> serviceType, BindToServiceResult bindResult)
	{
		IProjectService projectService = serviceType.Value.BindToProjectItem(this);
		if (projectService != null)
		{
			if (bindResult == BindToServiceResult.BindAsPrimary)
			{
				_orderedServices.Insert(0, projectService);
			}
			else
			{
				_orderedServices.Add(projectService);
			}
			_activeServices.Add(serviceType.Metadata, projectService);
		}
		_possibleServiceFactories.Remove(serviceType);
	}

	private BindToServiceResult ShouldBindService(IProjectServiceMetadataView metadata)
	{
		bool flag = metadata.BindsToModelDefinitionType == null;
		bool flag2 = false;
		if (metadata.BindsToModelDefinitionType != null)
		{
			foreach (string item in metadata.BindsToModelDefinitionType)
			{
				if (!string.IsNullOrEmpty(OverridingModelDefinitionType) && item == OverridingModelDefinitionType)
				{
					flag = true;
					flag2 = true;
					break;
				}
				if (item == DocumentTypeIdentifier)
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			List<string> list = new List<string>();
			if (metadata.BindsToKeywords != null)
			{
				foreach (string bindsToKeyword in metadata.BindsToKeywords)
				{
					string[] collection = bindsToKeyword.Split(new char[1] { ',' });
					list.AddRange(collection);
				}
			}
			if (list.Any())
			{
				flag = BindingKeywords.Intersect(list).Any();
			}
			if (flag && metadata.ExcludingKeywords != null)
			{
				List<string> list2 = new List<string>();
				foreach (string excludingKeyword in metadata.ExcludingKeywords)
				{
					string[] collection2 = excludingKeyword.Split(new char[1] { ',' });
					list2.AddRange(collection2);
				}
				flag = !BindingKeywords.Intersect(list2).Any();
			}
		}
		if (flag)
		{
			if (flag2)
			{
				return BindToServiceResult.BindAsPrimary;
			}
			return BindToServiceResult.BindAsSecondary;
		}
		return BindToServiceResult.DontBind;
	}

	private void IntializePossibleServices()
	{
		if (_possibleServiceFactories != null)
		{
			return;
		}
		_possibleServiceFactories = new List<Lazy<IProjectServiceInitialization, IProjectServiceMetadataView>>();
		foreach (Lazy<IProjectServiceInitialization, IProjectServiceMetadataView> projectServiceFactory in Project.ProjectServiceFactories)
		{
			if (ShouldBindService(projectServiceFactory.Metadata) != BindToServiceResult.DontBind)
			{
				_possibleServiceFactories.Add(projectServiceFactory);
			}
		}
	}

	public virtual void BeginLoad(Action<SourceFile, Exception> loadComplete, Dispatcher dispatcher)
	{
	}

	internal virtual void StorageManagerChanging(IStorageManager newStorageManager)
	{
	}

	public virtual void OnImportsSatisfied()
	{
	}
}
