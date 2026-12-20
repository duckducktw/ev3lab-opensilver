using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Windows.Threading;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Naming;
using NationalInstruments.SourceModel.Resources;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.SourceModel.Envoys;

[PartCreationPolicy(CreationPolicy.NonShared)]
[Export(typeof(SourceFileReference))]
public sealed class SourceFileReference : DefinitionReference, IReferencedFileProjectItem
{
	private class LoadCompleteDelegate
	{
		public Dispatcher Dispatcher { get; set; }

		public Action<SourceFile, Exception> Action { get; set; }

		public LoadCompleteDelegate(Dispatcher dispatcher, Action<SourceFile, Exception> action)
		{
			Dispatcher = dispatcher;
			Action = action;
		}
	}

	private SourceFile _referencedFile;

	private bool _loading;

	private string _fullStoragePath;

	private string _relativePath;

	private QualifiedName _streamName;

	private List<LoadCompleteDelegate> _loadCompleteDelegates;

	[Import]
	public AsyncTransactionAvoider AsyncTransactionAvoider { get; set; }

	public string RelativeStoragePath
	{
		get
		{
			UpdateRelativeStoragePath(force: false);
			return _relativePath;
		}
	}

	public string FullStoragePath
	{
		get
		{
			return _fullStoragePath;
		}
		set
		{
			string empty = string.Empty;
			empty = ((Project == null || Project.StorageManager == null || value == null) ? value : Project.StorageManager.MakeFullStoragePath(value));
			string fullStoragePath = _fullStoragePath;
			_fullStoragePath = empty;
			TransactionRecruiter.EnlistPropertyItem(this, "FullStoragePath", fullStoragePath, empty, (string v, TransactionItemCallbackReason _) =>
			{
				_fullStoragePath = v;
			}, TransactionHints.None);
			TransactionRecruiter.EnlistPropertyChanged(this, "StoragePath");
			TransactionRecruiter.EnlistPropertyChanged(this, "RelativeStoragePath");
		}
	}

	public string StoragePath
	{
		get
		{
			if (Project != null && Project.StorageManager != null && !string.IsNullOrEmpty(RelativeStoragePath))
			{
				return Project.StorageManager.ResolveLocation(FullStoragePath, RelativeStoragePath);
			}
			if (!string.IsNullOrEmpty(FullStoragePath))
			{
				return FullStoragePath;
			}
			return string.Empty;
		}
	}

	public bool LastLoadFailed { get; set; }

	public Exception LastLoadException { get; set; }

	string IReferencedFileProjectItem.StoragePath
	{
		get
		{
			return FullStoragePath;
		}
		set
		{
			FullStoragePath = value;
		}
	}

	public bool ReferencedFileLoaded => _referencedFile != null;

	public bool IsDirty
	{
		get
		{
			if (ReferencedFileLoaded && ReferencedFile.TransactionManager.IsDirty)
			{
				return true;
			}
			return false;
		}
	}

	string IReferencedFileProjectItem.Name => Name.ToString();

	public bool Persistent { get; set; }

	public bool NewlyImported
	{
		get
		{
			if (!ReferencedFileLoaded)
			{
				return false;
			}
			if (ReferencedFile.TransactionManager.DefaultDirtyState)
			{
				return true;
			}
			return false;
		}
	}

	public override SourceFile ReferencedFile
	{
		get
		{
			if (_referencedFile != null)
			{
				return _referencedFile;
			}
			if (!string.IsNullOrEmpty(StoragePath))
			{
				throw new InvalidOperationException("Must Async load source file before getting it.");
			}
			CreateReferencedFile();
			return _referencedFile;
		}
	}

	public override Definition Definition
	{
		get
		{
			if (_referencedFile != null)
			{
				return _referencedFile.MainDefinition;
			}
			return null;
		}
	}

	public SourceFileReference()
	{
		Persistent = true;
		_referencedFile = null;
	}

	internal override void InitializationComplete()
	{
		base.InitializationComplete();
		UpdateReferencedFileName();
	}

	internal void InitializeToPath(string storagePath, string relativeStoragePath, Stream stream)
	{
		_fullStoragePath = storagePath;
		if (!string.IsNullOrEmpty(relativeStoragePath))
		{
			_relativePath = relativeStoragePath;
		}
		if (stream != null)
		{
			LoadStreamComplete(DetermineModelDefinitionName(), stream, null);
		}
		FullStoragePathChanged(wasPreviouslySaved: false);
		UpdateReferencedFileName();
	}

	internal void InitializeToStream(Stream readStream, QualifiedName name)
	{
		_streamName = name;
		LoadStreamComplete(DetermineModelDefinitionName(), readStream, null);
		if (LastLoadFailed)
		{
			throw LastLoadException;
		}
		if (name == null || string.IsNullOrEmpty(name.ToString()))
		{
			name = Definition.Name;
		}
		if (name != null && Name != name)
		{
			Name = new QualifiedName(Project.GetUniqueStorageName(name.ToString()));
		}
		if (Name == null || string.IsNullOrEmpty(Name.ToString()))
		{
			Name = new QualifiedName(Project.GetUniqueStorageName(FileStorageManager.UntitledDocument));
		}
		using (IActiveTransaction activeTransaction = Definition.TransactionManager.BeginTransaction("Set Name", TransactionPurpose.NonUser))
		{
			if (Definition.Name != Name)
			{
				Definition.Name = Name;
			}
			ReferencedFile.Namespaces[0].Name = Project.Name;
			activeTransaction.Commit();
		}
		UpdateReferencedFileName();
		ReferencedFile.TransactionManager.DefaultDirtyState = true;
	}

	internal override void AddEnvoyKeywords()
	{
		base.AddEnvoyKeywords();
		AddBindingKeywords("SourceFileReference", immediate: false);
	}

	protected internal override void OnRootScopeChanged(RootScope oldRootScope)
	{
		base.OnRootScopeChanged(oldRootScope);
		if (RootScope != null && _referencedFile != null)
		{
			RootScope.Children.Add(_referencedFile);
		}
		if (_referencedFile != null)
		{
			oldRootScope.Children.Remove(_referencedFile);
		}
	}

	internal void UpdateRelativeStoragePath(bool force)
	{
		if ((!force && !string.IsNullOrEmpty(_relativePath)) || Project == null || Project.StorageManager == null)
		{
			return;
		}
		string text = Project.StorageManager.CreateRelativeStoragePath(FullStoragePath);
		if (text != _relativePath)
		{
			_relativePath = text;
			if (TransactionManager != null && Persistent)
			{
				TransactionManager.DefaultDirtyState = true;
			}
		}
	}

	protected internal override void OnParentChanged(Element oldParent)
	{
		base.OnParentChanged(oldParent);
		UpdateRelativeStoragePath(force: false);
		if (ReferencedFileLoaded && Parent != null)
		{
			PrepImmediateServices();
		}
	}

	protected override void OnParse(ContentState oldState)
	{
		base.OnParse(oldState);
		FullStoragePathChanged(wasPreviouslySaved: false);
	}

	public void FullStoragePathChanged(bool wasPreviouslySaved)
	{
		if (_fullStoragePath != null)
		{
			QualifiedName qualifiedName = new QualifiedName(Path.GetFileName(_fullStoragePath));
			if (Name != qualifiedName)
			{
				Name = qualifiedName;
				UpdateReferencedFileName();
			}
			if (wasPreviouslySaved && _referencedFile != null && Persistent)
			{
				_referencedFile.TransactionManager.DefaultDirtyState = true;
			}
		}
		UpdateRelativeStoragePath(force: true);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "newValue", Justification = "No")]
	internal void FullStoragePathChanged(string oldValue, string newValue)
	{
		FullStoragePathChanged(wasPreviouslySaved: true);
		if (!string.IsNullOrEmpty(StoragePath) && Project.StorageManager != null)
		{
			Project.StorageManager.ProjectItemRenamed(oldValue, null, null);
		}
	}

	public bool MatchesStoragePath(string storagePath)
	{
		string fileName = Project.StorageManager.GetFileName(StoragePath);
		string fileName2 = Project.StorageManager.GetFileName(storagePath);
		return string.Compare(fileName, fileName2, StringComparison.OrdinalIgnoreCase) == 0;
	}

	private void UpdateReferencedFileName()
	{
		if (_referencedFile != null && Definition != null && Definition.Name != Name)
		{
			using (IActiveTransaction activeTransaction = _referencedFile.TransactionManager.BeginTransaction("Name change due to save or load.", TransactionPurpose.User))
			{
				Definition.Name = Name;
				activeTransaction.Commit();
			}
			_referencedFile.TransactionManager.DiscardUnsafelyLastCommittedUserTransaction();
		}
	}

	public void BeginGetSourceFile(Dispatcher dispatcher, Action<SourceFile, Exception> getComplete)
	{
		if (_referencedFile == null)
		{
			if (!string.IsNullOrEmpty(StoragePath))
			{
				BeginLoad(getComplete, dispatcher);
				return;
			}
			CreateReferencedFile();
		}
		if (getComplete == null)
		{
			return;
		}
		if (dispatcher != null)
		{
			dispatcher.BeginInvoke((Action)(() =>
			{
				getComplete(_referencedFile, null);
			}));
		}
		else
		{
			getComplete(_referencedFile, null);
		}
	}

	internal override void StorageManagerChanging(IStorageManager newStorageManager)
	{
		if (string.IsNullOrEmpty(StoragePath) || (newStorageManager != null && newStorageManager.CanSeeLocation(Project.StorageManager, StoragePath)))
		{
			return;
		}
		if (!ReferencedFileLoaded)
		{
			BeginLoad((SourceFile s, Exception e) =>
			{
				FullStoragePath = null;
			}, Host.Dispatcher);
		}
		else
		{
			FullStoragePath = null;
		}
	}

	public void CloseReferencedFileIfSaved()
	{
		if (Project == null || Project.IsClosed)
		{
			CloseReferencedFile();
		}
		else if ((string.IsNullOrEmpty(StoragePath) || Project.StorageManager == null) && NewlyImported)
		{
			while (ReferencedFile.TransactionManager.HasUndoableTransactions)
			{
				ReferencedFile.TransactionManager.RollbackLastCommittedUserTransaction();
			}
			ReferencedFile.TransactionManager.DiscardAllTransactions();
		}
		else
		{
			CloseReferencedFile();
		}
	}

	public void CloseReferencedFile()
	{
		if (_referencedFile != null)
		{
			ClearServices();
			if (_referencedFile.TransactionManager != null)
			{
				_referencedFile.TransactionManager.NotifySourceFileLeaving();
			}
			_referencedFile.Remove();
			_referencedFile = null;
			OnPropertyChanged("ReferencedFile");
			if (Project != null && !Project.IsClosed && !IsDeleted && !string.IsNullOrEmpty(StoragePath))
			{
				BeginGetSourceFile(null, null);
			}
		}
	}

	private void CreateReferencedFile()
	{
		_referencedFile = Host.CreateInstance<SourceFile>();
		if (RootScope != null)
		{
			RootScope.Children.Add(_referencedFile);
		}
		_referencedFile.Envoy = this;
		OnPropertyChanged("ReferencedFile");
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "StorageManager", Justification = "TODO")]
	public override void BeginLoad(Action<SourceFile, Exception> loadComplete, Dispatcher dispatcher)
	{
		if (!Host.CheckAccess())
		{
			throw new InvalidOperationException("Begin Load must be called from the UI thread");
		}
		if (ReferencedFileLoaded)
		{
			loadComplete?.Invoke(Definition.File, null);
			return;
		}
		InitializeMainThreadDependencies();
		if (loadComplete != null)
		{
			if (_loadCompleteDelegates == null)
			{
				_loadCompleteDelegates = new List<LoadCompleteDelegate>();
			}
			_loadCompleteDelegates.Add(new LoadCompleteDelegate(dispatcher, loadComplete));
		}
		if (_loading)
		{
			return;
		}
		_loading = true;
		if (Parent is EmbeddedProjectReference && ((DefinitionReference)Parent).Definition is FolderLoaderDefinition)
		{
			EmbeddedProjectReference embeddedProjectReference = (EmbeddedProjectReference)Parent;
			IEnumerable<FolderLoaderDefinitionService> source = embeddedProjectReference.QueryService<ILoaderDefinitionService>().OfType<FolderLoaderDefinitionService>();
			FolderLoaderDefinitionService folderLoaderDefinitionService = source.Single();
			string name = DetermineModelDefinitionName();
			folderLoaderDefinitionService.OpenReadStream(StoragePath, null, (Stream s, Exception e) =>
			{
				LoadStreamComplete(name, s, e);
			});
		}
		else if (Project != null && Project.StorageManager != null)
		{
			string name2 = DetermineModelDefinitionName();
			Project.StorageManager.OpenReadStream(StoragePath, null, (Stream s, Exception e) =>
			{
				LoadStreamComplete(name2, s, e);
			});
		}
		else
		{
			LoadStreamComplete(string.Empty, null, new InvalidOperationException("Cannot load - no project StorageManager available"));
		}
	}

	private void InitializeMainThreadDependencies()
	{
		ReflectionHelpers.CacheXAPAssemblies();
		Host.GetExportedValue<XamlElementFactory>();
	}

	private string DetermineModelDefinitionName()
	{
		string text = Path.GetFileName(_fullStoragePath);
		if (text == null && !string.IsNullOrEmpty(_relativePath))
		{
			text = _relativePath;
		}
		else if (text == null && _streamName != null)
		{
			text = _streamName.ToString();
		}
		return text;
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "We are passing the exception through the delegate")]
	private void LoadStreamComplete(string name, Stream stream, Exception e)
	{
		_loading = true;
		SourceFile loadedFile = null;
		if (stream != null)
		{
			try
			{
				using Stream stream2 = stream;
				loadedFile = Host.CreateInstance<SourceFile>();
				loadedFile.Load(stream2, new ModelParserOptions
				{
					Name = name
				});
			}
			catch (Exception ex)
			{
				e = ex;
				loadedFile = null;
			}
		}
		if (Host.CheckAccess())
		{
			UIThreadFinishLoadStringComplete(loadedFile, e);
			return;
		}
		Host.Dispatcher.PlatformBeginInvokeBackground(() =>
		{
			UIThreadFinishLoadStringComplete(loadedFile, e);
		});
	}

	private void UIThreadFinishLoadStringComplete(SourceFile loadedFile, Exception e)
	{
		AsyncTransactionAvoider.DoActionWhenSafe(() =>
		{
			UIThreadFinishLoadStringCompleteCore(loadedFile, e);
		});
	}

	private void UIThreadFinishLoadStringCompleteCore(SourceFile loadedFile, Exception e)
	{
		X3Log.DebugLog.Assert(_referencedFile == null, "Referenced file should be null");
		if (e != null)
		{
			Console.WriteLine("LOAD EX [" + ((Name != null) ? Name.ToString() : "null") + "]: " + e);
			X3Log.DebugLog.ReportError(e, "Exception loading file: " + ((Name != null) ? Name.ToString() : "null"));
		}
		if (loadedFile != null && Project != null && !Project.IsClosed)
		{
			DocumentTypeIdentifier = loadedFile.MainDefinition.DocumentTypeIdentifier;
			SetOverridingModelDefinitionType(loadedFile.MainDefinition.OverridingModelDefinitionType);
			loadedFile.NotifyBackgroundLoadComplete();
			if (RootScope != null)
			{
				_referencedFile = loadedFile;
				_referencedFile.Envoy = this;
				RootScope.Children.Add(loadedFile);
				foreach (IQualifiedDependency item in loadedFile.MainDefinition.GetExternalDependencies(QualifiedDependentDepths.All).ToList())
				{
					Target.BeginLoad(item.Name, null, Host.Dispatcher);
				}
				LastLoadFailed = false;
				OnPropertyChanged("ReferencedFile");
				if (Project != null)
				{
					PrepImmediateServices();
				}
			}
			else
			{
				LastLoadFailed = true;
			}
		}
		else
		{
			LastLoadFailed = true;
			LastLoadException = e;
		}
		_loading = false;
		if (_loadCompleteDelegates == null)
		{
			return;
		}
		foreach (LoadCompleteDelegate loadCompleteDelegate in _loadCompleteDelegates)
		{
			if (loadCompleteDelegate.Dispatcher != null)
			{
				LoadCompleteDelegate localComplete = loadCompleteDelegate;
				localComplete.Dispatcher.BeginInvoke((Action)(() =>
				{
					localComplete.Action(_referencedFile, e);
				}));
			}
			else
			{
				loadCompleteDelegate.Action(_referencedFile, e);
			}
		}
		_loadCompleteDelegates = null;
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Allexceptionsarepassedtocaller")]
	public void WriteToStorage(Dispatcher dispatcher, SaveComplete saveComplete)
	{
		if (string.IsNullOrEmpty(StoragePath))
		{
			throw new InvalidOperationException("Storage Path must be set before saving.");
		}
		try
		{
			byte[] array = _referencedFile.Save();
			Stream stream = Project.StorageManager.BeginSave(this, StoragePath);
			stream?.Write(array, 0, array.Length);
			Project.StorageManager.EndSave(stream, dispatcher, saveComplete, (bool success, Exception error) =>
			{
				if (success && _referencedFile != null)
				{
					_referencedFile.TransactionManager.SetLastUserTransactionAsSaveMarker();
					_referencedFile.TransactionManager.DefaultDirtyState = false;
				}
			});
		}
		catch (Exception ex)
		{
			Exception e = ex;
			if (saveComplete == null)
			{
				return;
			}
			if (dispatcher != null)
			{
				dispatcher.BeginInvoke((Action)(() =>
				{
					saveComplete(success: false, e);
				}));
			}
			else
			{
				saveComplete(success: false, e);
			}
		}
	}

	public override void RemoveFromProject()
	{
		if (Project != null)
		{
			TransactionPurpose transactionType = ((!Persistent) ? TransactionPurpose.UserNonDirtying : TransactionPurpose.User);
			using IActiveTransaction transaction = ((Project.TransactionManager.ShouldBeginTransaction() == BeginTransactionState.ShouldBeginTransaction) ? Project.TransactionManager.BeginTransaction("Remove Project Item", transactionType) : null);
			base.RemoveFromProject();
			transaction.CheckNullCommit();
		}
	}

	public void DeleteReferencedFile()
	{
		if (Persistent && !string.IsNullOrEmpty(StoragePath) && Project.StorageManager != null)
		{
			Project.StorageManager.DeleteProjectItem(this, null, null);
		}
	}

	protected override void OnDeleting()
	{
		base.OnDeleting();
		if (_referencedFile != null)
		{
			using (IActiveTransaction activeTransaction = ((_referencedFile.TransactionManager != null && _referencedFile.TransactionManager.ShouldBeginTransaction() == BeginTransactionState.ShouldBeginTransaction) ? _referencedFile.TransactionManager.BeginTransaction("Refresh VILib", TransactionPurpose.NonUser) : null))
			{
				_referencedFile.Delete();
				activeTransaction?.Commit();
			}
		}
	}
}
