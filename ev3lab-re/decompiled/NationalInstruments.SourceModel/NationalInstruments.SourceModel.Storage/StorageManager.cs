using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Threading;
using System.Windows;
using System.Windows.Threading;
using NationalInstruments.Composition;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Storage;

public abstract class StorageManager : IStorageManager, INotifyPropertyChanged
{
	private bool _hasActiveReadOperations;

	private Queue<OpenReadStreamQueueItem> _openReadStreamQueue = new Queue<OpenReadStreamQueueItem>();

	[Import]
	public ICompositionHost Host { get; set; }

	public IStorageType StorageType { get; set; }

	public Project Project { get; private set; }

	public abstract bool SupportsFileBrowsing { get; }

	public virtual string SingleFileZipFilename => null;

	public bool SynchronousIO { get; set; }

	public bool HasActiveReadOperations
	{
		get
		{
			return _hasActiveReadOperations;
		}
		private set
		{
			if (value != _hasActiveReadOperations)
			{
				_hasActiveReadOperations = value;
				OnPropertyChanged("HasActiveReadOperations");
			}
		}
	}

	public int OpenReadStreamQueueCount
	{
		get
		{
			if (HasActiveReadOperations)
			{
				return _openReadStreamQueue.Count + 1;
			}
			return _openReadStreamQueue.Count;
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public virtual void OnPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public abstract StoragePathValidationResult ValidateStoragePath(string storagePath);

	public virtual void Initialize(Project project)
	{
		Project = project;
	}

	public abstract void InitializeStorage(Dispatcher dispatcher, Action<Exception> initializeComplete);

	public abstract string CreateRelativeStoragePath(string fullStoragePath);

	public abstract string ResolveLocation(string fullStoragePath, string relativePath);

	public abstract string MakeFullStoragePath(string storagePath);

	public abstract void PromptForStorageName(PromptForStorageNameOptions options, Dispatcher dispatcher, PromptForStorageNameComplete promptComplete);

	public void OpenReadStream(string name, Dispatcher dispatcher, OpenStreamComplete openComplete)
	{
		OpenReadStreamQueueItem item = new OpenReadStreamQueueItem(name, dispatcher, openComplete);
		_openReadStreamQueue.Enqueue(item);
		OnPropertyChanged("OpenReadStreamQueueCount");
		if (!HasActiveReadOperations)
		{
			QueueNextOpenReadStream();
		}
	}

	private void QueueNextOpenReadStream()
	{
		OpenReadStreamQueueItem nextItem = null;
		if (_openReadStreamQueue.Count > 0)
		{
			HasActiveReadOperations = true;
			nextItem = _openReadStreamQueue.Dequeue();
		}
		else
		{
			HasActiveReadOperations = false;
		}
		OnPropertyChanged("OpenReadStreamQueueCount");
		if (nextItem == null)
		{
			return;
		}
		if (SynchronousIO)
		{
			InternalOpenReadStream(nextItem.Name, (Stream stream, Exception e) =>
			{
				nextItem.Post(stream, e);
				QueueNextOpenReadStream();
			});
			return;
		}
		ThreadPool.QueueUserWorkItem((object o) =>
		{
			InternalOpenReadStream(nextItem.Name, (Stream stream, Exception e) =>
			{
				nextItem.Post(stream, e);
				Host.Dispatcher.PlatformBeginInvokeBackground(() =>
				{
					QueueNextOpenReadStream();
				});
			});
		});
	}

	public virtual void BeginBatchSave()
	{
	}

	public virtual void EndBatchSave(Dispatcher dispatcher, SaveComplete commitComplete)
	{
		if (commitComplete != null)
		{
			if (dispatcher != null)
			{
				dispatcher.BeginInvoke((Delegate)commitComplete, new object[2] { true, null });
			}
			else
			{
				commitComplete(success: true, null);
			}
		}
	}

	public abstract Stream BeginSave(Element forWho, string name);

	public abstract void EndSave(Stream saveStream, Dispatcher dispatcher, SaveComplete saveComplete, SaveComplete commitComplete);

	protected abstract void InternalOpenReadStream(string name, OpenStreamComplete openComplete);

	public abstract void DeleteProjectItem(Envoy item, Dispatcher dispatcher, SaveComplete deleteComplete);

	public virtual void ProjectItemRenamed(string oldFullStoragePath, Dispatcher dispatcher, SaveComplete renameComplete)
	{
		renameComplete?.Invoke(success: true, null);
	}

	public virtual void HandleError(string caption, Exception error)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (error != null)
		{
			NIMessageBox.Show(error.Message, caption, (MessageBoxButton)0);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public virtual bool CanSeeLocation(IStorageManager storageManager, string storagePath)
	{
		return false;
	}

	public virtual string GetDirectory(string path)
	{
		return string.Empty;
	}

	public virtual string GetFileName(string storagePath)
	{
		return storagePath;
	}

	public virtual bool FileExists(string fileName, string relativePathRoot)
	{
		return false;
	}
}
