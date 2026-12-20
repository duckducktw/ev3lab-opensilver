using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Windows.Threading;
using ICSharpCode.SharpZipLib.Silverlight.Zip;
using NationalInstruments.Core.Platform;
using NationalInstruments.SourceModel.Common;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.SourceModel.Storage;

public class ZipStorageManager : StorageManager, IDisposable
{
	private class BatchCommitCompleteDelegate
	{
		private SaveComplete _commitComplete;

		private Dispatcher _dispatcher;

		public BatchCommitCompleteDelegate(Dispatcher dispatcher, SaveComplete commitComplete)
		{
			_dispatcher = dispatcher;
			_commitComplete = commitComplete;
		}

		public void Post(bool success, Exception error)
		{
			if (_commitComplete != null)
			{
				if (_dispatcher != null)
				{
					_dispatcher.BeginInvoke((Delegate)_commitComplete, new object[2] { success, error });
				}
				else
				{
					_commitComplete(success, error);
				}
			}
		}
	}

	private class NamedMemoryStream : MemoryStream
	{
		public string Name { get; private set; }

		public NamedMemoryStream(string name)
		{
			Name = name;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Filename", Justification = "TODO")]
	public const string BackingStorageFilenamePropertyName = "BackingStorageFilename";

	private const CompressionMethod ZipCompressionMethod = CompressionMethod.Deflated;

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Filename", Justification = "TODO")]
	private string _backingStorageFilename;

	private ZipFile _zipFile;

	private MemoryStream _zipStream;

	private object _batchSaveLock = new object();

	private bool _hasBatchSaveInProgress;

	private Queue<BatchCommitCompleteDelegate> _batchCommitCompleteQueue = new Queue<BatchCommitCompleteDelegate>();

	private bool _disposed;

	public IStorageManager BackingStorageManager { get; set; }

	[Import]
	public IApplicationFeatureSet FeatureSet { get; set; }

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Filename", Justification = "TODO")]
	public string BackingStorageFilename
	{
		get
		{
			return _backingStorageFilename;
		}
		set
		{
			if (!(value == _backingStorageFilename))
			{
				_backingStorageFilename = value;
				OnPropertyChanged("BackingStorageFilename");
			}
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM005:BranchVariableMustBeInRangeOfCondition", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Filenames", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "SetZipStorage", Justification = "TODO")]
	public IEnumerable<string> Filenames
	{
		get
		{
			if (_zipFile != null)
			{
				List<string> list = new List<string>();
				for (int i = 0; i < _zipFile.Count; i++)
				{
					list.Add(_zipFile[i].Name);
				}
				return list;
			}
			throw new InvalidOperationException("ZIP file not initialized (SetZipStorage has not been called)");
		}
	}

	public override bool SupportsFileBrowsing => false;

	public bool UserInitiatedSaveInProgress { get; set; }

	public bool SavingToMemoryOnlyInProgress { get; set; }

	public bool CopyZipToStream(Stream stream)
	{
		if (_zipStream != null)
		{
			_zipStream.Position = 0L;
			_zipStream.CopyTo(stream);
			return true;
		}
		return false;
	}

	public override void HandleError(string caption, Exception error)
	{
		if (BackingStorageManager != null)
		{
			BackingStorageManager.HandleError(caption, error);
		}
		else
		{
			base.HandleError(caption, error);
		}
	}

	public void SetZipStorage(Stream zipStream)
	{
		try
		{
			if (zipStream != null)
			{
				_zipStream = GetMemoryStream(zipStream);
			}
			else
			{
				_zipStream = new MemoryStream();
			}
			_zipFile = new ZipFile(_zipStream);
			_zipFile.EntryFactory = new InMemoryEntryFactory();
		}
		catch (ZipException)
		{
			if (_zipFile != null)
			{
				_zipFile.Close();
				_zipFile = null;
			}
			if (_zipStream != null)
			{
				_zipStream.Dispose();
				_zipStream = null;
			}
			throw new ArgumentException("Error reading the given stream as a ZIP", "zipStream");
		}
		finally
		{
			zipStream?.Close();
		}
	}

	public long GetFileSize(string fileName)
	{
		if (_zipFile != null)
		{
			for (int i = 0; i < _zipFile.Count; i++)
			{
				if (_zipFile[i].IsFile && _zipFile[i].Name == fileName)
				{
					return _zipFile[i].Size;
				}
			}
		}
		return -1L;
	}

	private static MemoryStream GetMemoryStream(Stream stream)
	{
		MemoryStream result = null;
		MemoryStream memoryStream = null;
		try
		{
			if (stream.CanSeek)
			{
				int num = (int)stream.Length;
				byte[] buffer = new byte[num];
				stream.Read(buffer, 0, num);
				memoryStream = new MemoryStream(num);
				memoryStream.Write(buffer, 0, num);
				result = memoryStream;
				memoryStream = null;
			}
			else
			{
				memoryStream = new MemoryStream();
				byte[] buffer2 = new byte[4096];
				int num2 = 0;
				do
				{
					num2 = stream.Read(buffer2, 0, 4096);
					memoryStream.Write(buffer2, 0, num2);
				}
				while (num2 > 0);
				result = memoryStream;
				memoryStream = null;
			}
		}
		finally
		{
			memoryStream?.Dispose();
		}
		return result;
	}

	public override StoragePathValidationResult ValidateStoragePath(string storagePath)
	{
		if (storagePath.Length > 255)
		{
			return StoragePathValidationResult.PathTooLong;
		}
		if (string.IsNullOrEmpty(storagePath) || storagePath.StartsWith(" ", StringComparison.Ordinal))
		{
			return StoragePathValidationResult.InvalidPath;
		}
		if (storagePath.IndexOfAny(Path.GetInvalidPathChars()) > -1)
		{
			return StoragePathValidationResult.InvalidPath;
		}
		string text = null;
		try
		{
			text = Path.GetDirectoryName(storagePath);
		}
		catch (ArgumentException)
		{
			return StoragePathValidationResult.InvalidPath;
		}
		if (Path.IsPathRooted(storagePath) || storagePath.IndexOfAny(new char[3] { ':', '*', '?' }) > -1 || text.IndexOf('.') > -1)
		{
			return StoragePathValidationResult.InvalidPath;
		}
		return StoragePathValidationResult.NoError;
	}

	public override void InitializeStorage(Dispatcher dispatcher, Action<Exception> initializeComplete)
	{
		if (_zipFile == null)
		{
			SetZipStorage(null);
		}
		if (dispatcher == null)
		{
			initializeComplete(null);
			return;
		}
		object[] array = new object[1];
		dispatcher.BeginInvoke((Delegate)initializeComplete, array);
	}

	public override string CreateRelativeStoragePath(string fullStoragePath)
	{
		return fullStoragePath ?? string.Empty;
	}

	public override string ResolveLocation(string fullStoragePath, string relativePath)
	{
		return fullStoragePath ?? string.Empty;
	}

	public override string MakeFullStoragePath(string storagePath)
	{
		return storagePath ?? string.Empty;
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "SetZipStorage", Justification = "TODO")]
	private void SaveZip(Dispatcher dispatcher, SaveComplete saveComplete)
	{
		AssertPermissionToWriteToBackingStorage();
		if (_zipStream != null)
		{
			if (BackingStorageManager != null && !string.IsNullOrEmpty(BackingStorageFilename) && !SavingToMemoryOnlyInProgress)
			{
				Stream stream = BackingStorageManager.BeginSave(null, BackingStorageFilename);
				if (stream != null)
				{
					_zipStream.Position = 0L;
					_zipStream.CopyTo(stream);
					BackingStorageManager.EndSave(stream, dispatcher, null, saveComplete);
				}
				else
				{
					saveComplete?.Invoke(success: false, null);
				}
			}
			else if (saveComplete != null)
			{
				if (dispatcher != null)
				{
					dispatcher.BeginInvoke((Delegate)saveComplete, new object[2] { true, null });
				}
				else
				{
					saveComplete(success: true, null);
				}
			}
			return;
		}
		throw new InvalidOperationException("ZIP file not initialized (SetZipStorage has not been called)");
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "EndSave", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "BeginSave", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "ZipStorageManager", Justification = "TODO")]
	public override void PromptForStorageName(PromptForStorageNameOptions options, Dispatcher dispatcher, PromptForStorageNameComplete promptComplete)
	{
		if (options.PromptForOpen)
		{
			if (options.ForProject)
			{
				throw new NotSupportedException("Cannot browse to load a project - already in the context of a project ZIP.");
			}
			throw new NotImplementedException("Cannot currently browse for specific files in a ZipStorageManager");
		}
		if (options.OpenStream)
		{
			throw new NotSupportedException("Cannot open a stream for write without going through BeginSave / EndSave");
		}
		SaveDataDialog dlg = new SaveDataDialog(string.Empty, options.Pattern, this, Project);
		dlg.ShowModal(Host.GetExportedValue<IUserInterface>().ActiveRootVisual, (BaseWindow window, object state) =>
		{
			if (dlg.DialogOK)
			{
				FileStreamInfo fileStreamInfo = new FileStreamInfo(dlg.FullFilename, dlg.FullFilename, null);
				promptComplete(new FileStreamInfo[1] { fileStreamInfo }, null);
			}
			else
			{
				promptComplete(null, null);
			}
		}, null);
	}

	public override void BeginBatchSave()
	{
		AssertPermissionToWriteToBackingStorage();
		lock (_batchSaveLock)
		{
			_hasBatchSaveInProgress = true;
		}
	}

	public override void EndBatchSave(Dispatcher dispatcher, SaveComplete commitComplete)
	{
		SaveZip(null, (bool success, Exception error) =>
		{
			if (commitComplete != null)
			{
				if (dispatcher != null)
				{
					dispatcher.BeginInvoke((Delegate)commitComplete, new object[2] { success, error });
				}
				else
				{
					commitComplete(success, error);
				}
			}
			lock (_batchSaveLock)
			{
				foreach (BatchCommitCompleteDelegate item in _batchCommitCompleteQueue)
				{
					item.Post(success, error);
				}
				_batchCommitCompleteQueue.Clear();
				_hasBatchSaveInProgress = false;
			}
		});
	}

	private void AssertPermissionToWriteToBackingStorage()
	{
		if (!FeatureSet.WebUIBuilderSavingIdiosyncrasiesEnabled && !UserInitiatedSaveInProgress)
		{
			_ = SavingToMemoryOnlyInProgress;
		}
	}

	public override Stream BeginSave(Element forWho, string name)
	{
		if (!FeatureSet.WebUIBuilderSavingIdiosyncrasiesEnabled && !UserInitiatedSaveInProgress && !SavingToMemoryOnlyInProgress)
		{
			_ = forWho is Project;
		}
		return new NamedMemoryStream(name);
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "SetZipStorage", Justification = "TODO")]
	public override void EndSave(Stream saveStream, Dispatcher dispatcher, SaveComplete saveComplete, SaveComplete commitComplete)
	{
		if (_zipFile != null)
		{
			if (!(saveStream is NamedMemoryStream namedMemoryStream))
			{
				throw new ArgumentException("Invalid stream passed to EndSave", "saveStream");
			}
			Exception ex = null;
			try
			{
				_zipFile.BeginUpdate();
				int num = _zipFile.FindEntry(namedMemoryStream.Name, ignoreCase: true);
				if (num > -1)
				{
					_zipFile.Delete(_zipFile[num]);
				}
				bool useUnicodeText = true;
				_zipFile.Add(new InMemoryStaticDataSource(namedMemoryStream.ToArray()), namedMemoryStream.Name, CompressionMethod.Deflated, useUnicodeText);
				_zipFile.CommitUpdate();
			}
			catch (ZipException ex2)
			{
				ex = ex2;
			}
			finally
			{
				namedMemoryStream.Dispose();
			}
			bool flag = ex == null;
			if (flag && FeatureSet.WebUIBuilderSavingIdiosyncrasiesEnabled)
			{
				bool flag2 = true;
				lock (_batchSaveLock)
				{
					if (_hasBatchSaveInProgress)
					{
						_batchCommitCompleteQueue.Enqueue(new BatchCommitCompleteDelegate(dispatcher, commitComplete));
						flag2 = false;
					}
				}
				if (flag2)
				{
					SaveZip(dispatcher, commitComplete);
				}
			}
			else if (commitComplete != null)
			{
				if (dispatcher != null)
				{
					dispatcher.BeginInvoke((Delegate)commitComplete, new object[2] { flag, ex });
				}
				else
				{
					commitComplete(flag, ex);
				}
			}
			if (saveComplete != null)
			{
				if (dispatcher != null)
				{
					dispatcher.BeginInvoke((Delegate)saveComplete, new object[2] { flag, ex });
				}
				else
				{
					saveComplete(flag, ex);
				}
			}
			return;
		}
		throw new InvalidOperationException("ZIP file not initialized (SetZipStorage has not been called)");
	}

	public void OpenReadStreamSynchronously(string name, OpenStreamComplete openComplete)
	{
		InternalOpenReadStream(name, openComplete);
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "SetZipStorage", Justification = "TODO")]
	protected override void InternalOpenReadStream(string name, OpenStreamComplete openComplete)
	{
		if (_zipFile != null)
		{
			Exception errorInfo = null;
			Stream stream = null;
			ZipEntry entry = _zipFile.GetEntry(name);
			if (entry != null)
			{
				stream = _zipFile.GetInputStream(entry);
			}
			else
			{
				errorInfo = new IOException("Couldn't read file: " + name);
			}
			openComplete?.Invoke(stream, errorInfo);
			return;
		}
		throw new InvalidOperationException("ZIP file not initialized (SetZipStorage has not been called)");
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "SetZipStorage", Justification = "TODO")]
	public override void DeleteProjectItem(Envoy item, Dispatcher dispatcher, SaveComplete deleteComplete)
	{
		if (item is IReferencedFileProjectItem referencedFileProjectItem)
		{
			DeleteFileFromZip(referencedFileProjectItem.StoragePath, dispatcher, deleteComplete);
		}
		else if (item.DocumentTypeIdentifier == "NationalInstruments.ExternalFileSupport.Modeling.ExternalFileType")
		{
			DeleteFileFromZip(item.Name.ToString(), dispatcher, deleteComplete);
		}
	}

	public void DeleteFileFromZip(string storagePath, Dispatcher dispatcher, SaveComplete deleteComplete)
	{
		if (_zipFile != null)
		{
			if (!string.IsNullOrEmpty(storagePath))
			{
				Exception ex = null;
				try
				{
					_zipFile.BeginUpdate();
					_zipFile.Delete(storagePath);
					_zipFile.CommitUpdate();
				}
				catch (ZipException ex2)
				{
					ex = ex2;
				}
				bool flag = ex == null;
				if (flag && FeatureSet.WebUIBuilderSavingIdiosyncrasiesEnabled)
				{
					bool flag2 = true;
					lock (_batchSaveLock)
					{
						if (_hasBatchSaveInProgress)
						{
							_batchCommitCompleteQueue.Enqueue(new BatchCommitCompleteDelegate(dispatcher, deleteComplete));
							flag2 = false;
						}
					}
					if (flag2)
					{
						SaveZip(dispatcher, deleteComplete);
					}
				}
				else if (deleteComplete != null)
				{
					if (dispatcher != null)
					{
						dispatcher.BeginInvoke((Delegate)deleteComplete, new object[2] { flag, ex });
					}
					else
					{
						deleteComplete(flag, ex);
					}
				}
			}
			else
			{
				deleteComplete?.Invoke(success: true, null);
			}
			return;
		}
		throw new InvalidOperationException("ZIP file not initialized (SetZipStorage has not been called)");
	}

	public override void ProjectItemRenamed(string oldFullStoragePath, Dispatcher dispatcher, SaveComplete renameComplete)
	{
		DeleteFileFromZip(oldFullStoragePath, dispatcher, renameComplete);
	}

	public override bool FileExists(string fileName, string relativePathRoot)
	{
		if (string.IsNullOrEmpty(fileName) || _zipFile == null)
		{
			return false;
		}
		return Filenames.Where((string s) => s == fileName || (relativePathRoot != null && s == Path.Combine(relativePathRoot, fileName))).Count() > 0;
	}

	public override string GetDirectory(string path)
	{
		return Path.GetDirectoryName(path);
	}

	public override string GetFileName(string storagePath)
	{
		return Path.GetFileName(storagePath);
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "SetZipStorage", Justification = "TODO")]
	public void RenameItemInZip(string oldName, string newName, Dispatcher dispatcher, SaveComplete renameComplete)
	{
		if (_zipFile != null)
		{
			_zipFile.BeginUpdate();
			ZipEntry entry = _zipFile.GetEntry(oldName);
			if (entry == null)
			{
				throw new ArgumentException("File to rename does not exist in ZIP", "oldName");
			}
			Stream inputStream = _zipFile.GetInputStream(entry);
			using (MemoryStream memoryStream = GetMemoryStream(inputStream))
			{
				_zipFile.Delete(oldName);
				bool useUnicodeText = true;
				_zipFile.Add(new InMemoryStaticDataSource(memoryStream.ToArray()), newName, CompressionMethod.Deflated, useUnicodeText);
				_zipFile.CommitUpdate();
			}
			if (FeatureSet.WebUIBuilderSavingIdiosyncrasiesEnabled)
			{
				bool flag = true;
				lock (_batchSaveLock)
				{
					if (_hasBatchSaveInProgress)
					{
						_batchCommitCompleteQueue.Enqueue(new BatchCommitCompleteDelegate(dispatcher, renameComplete));
						flag = false;
					}
				}
				if (flag)
				{
					SaveZip(dispatcher, renameComplete);
				}
			}
			else
			{
				renameComplete?.Invoke(success: true, null);
			}
			return;
		}
		throw new InvalidOperationException("ZIP file not initialized (SetZipStorage has not been called)");
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM007:DoNotThrowExceptionsDirectly", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "SetZipStorage", Justification = "TODO")]
	public void UpdateItemInZip(string name, MemoryStream stream, Dispatcher dispatcher, SaveComplete operationComplete)
	{
		if (_zipFile != null)
		{
			_zipFile.BeginUpdate();
			ZipEntry entry = _zipFile.GetEntry(name);
			if (entry != null)
			{
				_zipFile.Delete(name);
			}
			bool useUnicodeText = true;
			_zipFile.Add(new InMemoryStaticDataSource(stream.ToArray()), name, CompressionMethod.Deflated, useUnicodeText);
			_zipFile.CommitUpdate();
			if (FeatureSet.WebUIBuilderSavingIdiosyncrasiesEnabled)
			{
				bool flag = true;
				lock (_batchSaveLock)
				{
					if (_hasBatchSaveInProgress)
					{
						_batchCommitCompleteQueue.Enqueue(new BatchCommitCompleteDelegate(dispatcher, operationComplete));
						flag = false;
					}
				}
				if (flag)
				{
					SaveZip(dispatcher, operationComplete);
				}
			}
			else
			{
				operationComplete?.Invoke(success: true, null);
			}
			return;
		}
		throw new InvalidOperationException("ZIP file not initialized (SetZipStorage has not been called)");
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
		Close();
	}

	public void Close()
	{
		if (_zipFile != null)
		{
			_zipFile.Close();
			_zipFile = null;
		}
		if (_zipStream != null)
		{
			_zipStream.Flush();
			_zipStream.Close();
			_zipStream = null;
		}
	}
}
