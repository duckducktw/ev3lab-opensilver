using System;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Documents;
using NationalInstruments.Shell;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.SourceModel.Storage;

namespace NationalInstruments.X3.Base;

public class X3ProjectInstance : IWeakEventListener, INotifyPropertyChanged, IDisposable
{
	public const string ProjectFileNamePropertyName = "ProjectFileName";

	public const string ProjectFilePathPropertyName = "ProjectFilePath";

	private bool _disposed;

	private IStorageManager _lastStorageManager;

	private AdornerDecorator _adornerDecorator;

	private StudioWindow _rootVisual;

	private string _projectFileName;

	private string _projectFilePath;

	public bool IsDirty
	{
		get
		{
			ThrowIfDisposed();
			return Project.TransactionManager.IsDirty;
		}
	}

	public AdornerDecorator AdornerDecorator
	{
		get
		{
			ThrowIfDisposed();
			return _adornerDecorator;
		}
		private set
		{
			ThrowIfDisposed();
			_adornerDecorator = value;
		}
	}

	public StudioWindow RootVisual
	{
		get
		{
			ThrowIfDisposed();
			return _rootVisual;
		}
		private set
		{
			ThrowIfDisposed();
			_rootVisual = value;
		}
	}

	public IDocumentManager DocumentManager
	{
		get
		{
			ThrowIfDisposed();
			return GetExportedValue<IDocumentManager>();
		}
	}

	public Project Project
	{
		get
		{
			ThrowIfDisposed();
			return DocumentManager.ActiveProject;
		}
	}

	public bool HasBeenSaved
	{
		get
		{
			string text = ((Project.StorageManager is ZipStorageManager zipStorageManager) ? zipStorageManager.BackingStorageFilename : null);
			return text != null;
		}
	}

	private string NeverBeenSavedName { get; set; }

	public string ProjectFileName
	{
		get
		{
			ThrowIfDisposed();
			return _projectFileName;
		}
		set
		{
			ThrowIfDisposed();
			if (!(_projectFileName == value))
			{
				_projectFileName = value;
				NotifyPropertyChanged("ProjectFileName");
			}
		}
	}

	public string ProjectFilePath
	{
		get
		{
			ThrowIfDisposed();
			return _projectFilePath;
		}
		set
		{
			ThrowIfDisposed();
			if (!(_projectFilePath == value))
			{
				_projectFilePath = value;
				NotifyPropertyChanged("ProjectFilePath");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public X3ProjectInstance(StudioWindow studioWindow)
	{
		RootVisual = studioWindow;
		AdornerDecorator = new AdornerDecorator();
		AdornerDecorator.Child = (FrameworkElement)(object)RootVisual;
		PropertyChangedEventManager.AddListener(GetExportedValue<IDocumentManager>(), this, string.Empty);
		RefreshForNewProject();
	}

	private void RefreshForNewProject()
	{
		ThrowIfDisposed();
		if (_lastStorageManager != null)
		{
			PropertyChangedEventManager.RemoveListener(_lastStorageManager, this, string.Empty);
		}
		PropertyChangedEventManager.AddListener(Project.StorageManager, this, string.Empty);
		_lastStorageManager = Project.StorageManager;
		RefreshProjectFileName();
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		ThrowIfDisposed();
		if (e is PropertyChangedEventArgs)
		{
			string propertyName = ((PropertyChangedEventArgs)e).PropertyName;
			if (sender == DocumentManager && propertyName == "ActiveProject")
			{
				RefreshForNewProject();
			}
			if (sender == Project.StorageManager && propertyName == "BackingStorageFilename")
			{
				RefreshProjectFileName();
			}
		}
		return true;
	}

	public void SetNeverBeenSavedName(string name)
	{
		ThrowIfDisposed();
		NeverBeenSavedName = name;
		RefreshProjectFileName();
	}

	private void RefreshProjectFileName()
	{
		ThrowIfDisposed();
		string text = ((Project.StorageManager is ZipStorageManager zipStorageManager) ? zipStorageManager.BackingStorageFilename : null);
		if (text != null)
		{
			ProjectFileName = Path.GetFileName(text);
			ProjectFilePath = text;
		}
		else
		{
			ProjectFileName = NeverBeenSavedName;
			ProjectFilePath = null;
		}
	}

	protected void NotifyPropertyChanged(string propertyName)
	{
		ThrowIfDisposed();
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public T GetExportedValue<T>()
	{
		ThrowIfDisposed();
		return RootVisual.Host.GetExportedValue<T>();
	}

	private void ThrowIfDisposed()
	{
		if (_disposed)
		{
			throw new ObjectDisposedException(GetType().ToString());
		}
	}

	~X3ProjectInstance()
	{
		Dispose(disposing: false);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			_disposed = true;
			if (disposing)
			{
				_rootVisual = null;
			}
		}
	}
}
