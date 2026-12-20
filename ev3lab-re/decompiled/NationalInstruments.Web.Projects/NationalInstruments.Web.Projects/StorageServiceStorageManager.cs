using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.IO.IsolatedStorage;
using System.Windows;
using System.Windows.Threading;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.SourceModel.Storage;
using NationalInstruments.Web.StorageServices;
using NationalInstruments.Web.StorageServices.Project;

namespace NationalInstruments.Web.Projects;

public abstract class StorageServiceStorageManager : StorageManager
{
	protected class PromptForStorageNameState
	{
		public IProjectProvider ProjectProvider { get; set; }

		public string ItemId { get; set; }

		public Dispatcher Dispatcher { get; private set; }

		public PromptForStorageNameComplete OnComplete { get; private set; }

		public PromptForStorageNameState(string itemId, Dispatcher dispatcher, PromptForStorageNameComplete onComplete)
		{
			ItemId = itemId;
			Dispatcher = dispatcher;
			OnComplete = onComplete;
		}
	}

	internal class WebItemSaveStream : Stream
	{
		private Stream _wrappedStream;

		private IProjectItemSaveable _itemSaveable;

		private StorageServiceStorageManager _storageManager;

		public IProjectItemSaveable ItemSaveable => _itemSaveable;

		public override bool CanTimeout => _wrappedStream.CanTimeout;

		public override int ReadTimeout
		{
			get
			{
				return _wrappedStream.ReadTimeout;
			}
			set
			{
				_wrappedStream.ReadTimeout = value;
			}
		}

		public override int WriteTimeout
		{
			get
			{
				return _wrappedStream.WriteTimeout;
			}
			set
			{
				_wrappedStream.WriteTimeout = value;
			}
		}

		public override bool CanRead => _wrappedStream.CanRead;

		public override bool CanSeek => _wrappedStream.CanSeek;

		public override bool CanWrite => _wrappedStream.CanWrite;

		public override long Length => _wrappedStream.Length;

		public override long Position
		{
			get
			{
				return _wrappedStream.Position;
			}
			set
			{
				_wrappedStream.Position = value;
			}
		}

		public WebItemSaveStream(IProjectItemSaveable itemSaveable, StorageServiceStorageManager storageManager)
		{
			_storageManager = storageManager;
			_itemSaveable = itemSaveable;
			_wrappedStream = itemSaveable.Stream;
		}

		public void SaveAsync(Dispatcher dispatcher, SaveComplete saveComplete)
		{
			if (_wrappedStream == null || _itemSaveable == null)
			{
				throw new InvalidOperationException("Already saved");
			}
			_ = _storageManager.ProjectProvider;
			_itemSaveable.SaveAsync((SaveItemCompletedEventArgs args) =>
			{
				_wrappedStream.Close();
				_wrappedStream.Dispose();
				_wrappedStream = null;
				_itemSaveable.Dispose();
				_itemSaveable = null;
				if (saveComplete != null)
				{
					bool flag = !args.Cancelled && args.Error == null;
					if (dispatcher != null)
					{
						dispatcher.BeginInvoke((Delegate)saveComplete, new object[2] { flag, args.Error });
					}
					else
					{
						saveComplete(flag, args.Error);
					}
				}
			});
		}

		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return _wrappedStream.BeginRead(buffer, offset, count, callback, state);
		}

		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return _wrappedStream.BeginWrite(buffer, offset, count, callback, state);
		}

		public new void Dispose()
		{
			_wrappedStream = null;
			if (_itemSaveable != null)
			{
				_itemSaveable.Dispose();
			}
			GC.SuppressFinalize(this);
		}

		public override int EndRead(IAsyncResult asyncResult)
		{
			return _wrappedStream.EndRead(asyncResult);
		}

		public override void Close()
		{
			if (_wrappedStream != null)
			{
				_wrappedStream.Close();
			}
		}

		public override void EndWrite(IAsyncResult asyncResult)
		{
			_wrappedStream.EndWrite(asyncResult);
		}

		public override int ReadByte()
		{
			return _wrappedStream.ReadByte();
		}

		public override void WriteByte(byte value)
		{
			_wrappedStream.WriteByte(value);
		}

		public override void Flush()
		{
			_wrappedStream.Flush();
		}

		public override int Read(byte[] buffer, int offset, int count)
		{
			return _wrappedStream.Read(buffer, offset, count);
		}

		public override long Seek(long offset, SeekOrigin origin)
		{
			return _wrappedStream.Seek(offset, origin);
		}

		public override void SetLength(long value)
		{
			_wrappedStream.SetLength(value);
		}

		public override void Write(byte[] buffer, int offset, int count)
		{
			_wrappedStream.Write(buffer, offset, count);
		}
	}

	private const string DefaultProjectFilename = "Project.lvprojx";

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF004:InstanceFieldsArePrefixedWithUnderscore", Justification = "TODO")]
	internal ProjectServicesClient Client;

	private IProjectProvider _projectProvider;

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "IProjectProvider", Justification = "TODO")]
	public IProjectProvider ProjectProvider
	{
		get
		{
			return _projectProvider;
		}
		set
		{
			if (_projectProvider == null)
			{
				_projectProvider = value;
				return;
			}
			throw new InvalidOperationException("Cannot change IProjectProvider after initializing it");
		}
	}

	[Import]
	public WebProjectErrorHelper WebProjectErrorHelper { get; set; }

	public override bool SupportsFileBrowsing => false;

	protected abstract int MaxPathLength { get; }

	public string Description { get; set; }

	internal BaseWindow ActiveModalDialog { get; private set; }

	public override string CreateRelativeStoragePath(string fullStoragePath)
	{
		return fullStoragePath;
	}

	public override string ResolveLocation(string fullStoragePath, string relativePath)
	{
		return fullStoragePath;
	}

	public override string MakeFullStoragePath(string storagePath)
	{
		return storagePath;
	}

	public override StoragePathValidationResult ValidateStoragePath(string storagePath)
	{
		if (string.IsNullOrEmpty(storagePath) || !ProjectServicesClient.IsValidItemIdentifier(storagePath, checkExtension: true) || storagePath.Contains("/"))
		{
			return StoragePathValidationResult.InvalidPath;
		}
		if (storagePath.Length > MaxPathLength)
		{
			return StoragePathValidationResult.PathTooLong;
		}
		return StoragePathValidationResult.NoError;
	}

	public abstract ProjectServicesClient CreateProjectServicesClient();

	public override void InitializeStorage(Dispatcher dispatcher, Action<Exception> initializeComplete)
	{
		Client = CreateProjectServicesClient();
		if (Client != null)
		{
			string text = Project.StoragePath;
			int num = text.LastIndexOf('.');
			if (num > -1)
			{
				text = text.Substring(0, num);
			}
			ProjectMetadata metadata = new ProjectMetadata(text, Project.StoragePath);
			Client.CreateProjectAsync(metadata, null, (CreateProjectCompletedEventArgs e) =>
			{
				OnProjectStateComplete(e, Client, metadata, dispatcher, initializeComplete);
			});
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	protected void ShowServiceError(string title, WebProjectError error)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		NIMessageBox.Show(title + ":\n\n" + error.Error + "\n\n" + error.Suggestions + "\n\n", title, (MessageBoxButton)0);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "metadata", Justification = "TODO")]
	private void OnProjectStateComplete(CreateProjectCompletedEventArgs e, ProjectServicesClient client, ProjectMetadata metadata, Dispatcher dispatcher, Action<Exception> setComplete)
	{
		if (e.Error == null)
		{
			ProjectProvider = client.CreateProjectProvider(e.ProjectId);
		}
		else
		{
			ShowServiceError("Create Project failed", WebProjectErrorHelper.GetErrorMessage(e.Error));
		}
		if (dispatcher != null)
		{
			dispatcher.BeginInvoke((Action)(() =>
			{
				setComplete(e.Error);
			}));
		}
		else
		{
			setComplete(e.Error);
		}
	}

	private void ShowOpenProject(Dispatcher dispatcher, PromptForStorageNameComplete promptComplete)
	{
		PromptForStorageNameState userState = new PromptForStorageNameState(null, dispatcher, promptComplete);
		if (Client == null)
		{
			Client = CreateProjectServicesClient();
		}
		OpenWebProjectDialog openWebProjectDialog = Host.CreateInstance<OpenWebProjectDialog>();
		openWebProjectDialog.Initialize(StorageType);
		ActiveModalDialog = openWebProjectDialog;
		openWebProjectDialog.ShowModal(Host.GetExportedValue<IUserInterface>().ActiveRootVisual, OnOpenProjectComplete, userState);
	}

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Filename", Justification = "TODO")]
	protected virtual string GetProjectFilename(ProjectMetadata project)
	{
		return project.RootItem;
	}

	private void OnOpenProjectComplete(BaseWindow window, object state)
	{
		PromptForStorageNameState storageState = state as PromptForStorageNameState;
		OpenWebProjectDialog openWebProjectDialog = window as OpenWebProjectDialog;
		if (storageState == null || openWebProjectDialog == null)
		{
			return;
		}
		ActiveModalDialog = null;
		if (!openWebProjectDialog.DialogOK)
		{
			return;
		}
		ProjectMetadata selectedProject = openWebProjectDialog.SelectedProject;
		if (selectedProject == null || openWebProjectDialog.Client == null)
		{
			return;
		}
		IProjectProvider projectProvider = (ProjectProvider = openWebProjectDialog.Client.CreateProjectProvider(selectedProject.Id));
		storageState.ItemId = GetProjectFilename(selectedProject);
		if (string.IsNullOrEmpty(storageState.ItemId))
		{
			storageState.ItemId = "Project.lvprojx";
		}
		storageState.ProjectProvider = projectProvider;
		InternalOpenReadStream(storageState.ItemId, (Stream stream, Exception error) =>
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			if (error != null)
			{
				NIMessageBox.Show("Could not load project file.", "Error loading project", (MessageBoxButton)0);
			}
			List<FileStreamInfo> fileInfo = new List<FileStreamInfo>();
			fileInfo.Add(new FileStreamInfo(storageState.ItemId, storageState.ItemId, stream));
			if (storageState.Dispatcher != null)
			{
				storageState.Dispatcher.BeginInvoke((Action)(() =>
				{
					storageState.OnComplete(fileInfo, error);
				}));
			}
			else
			{
				storageState.OnComplete(fileInfo, error);
			}
		});
	}

	public override void PromptForStorageName(PromptForStorageNameOptions options, Dispatcher dispatcher, PromptForStorageNameComplete promptComplete)
	{
		if (options.ForWho == null)
		{
			if (options.ForProject)
			{
				ShowOpenProject(dispatcher, promptComplete);
				return;
			}
			throw new NotImplementedException("Cannot browse for files with Storage Service backed project");
		}
		if (ProjectProvider == null && options.OpenStream)
		{
			throw new InvalidOperationException("Project State must be initialized before saving");
		}
		if (options.ForWho is SourceFileReference)
		{
			ShowSaveDocument((SourceFileReference)options.ForWho, options.Pattern, options.OpenStream, dispatcher, promptComplete);
		}
		else
		{
			if (!(options.ForWho is Project))
			{
				return;
			}
			SaveDataDialog dlg = new SaveDataDialog(string.Empty, options.Pattern, this, Project);
			ActiveModalDialog = dlg;
			dlg.ShowModal(Host.GetExportedValue<IUserInterface>().ActiveRootVisual, (BaseWindow window, object state) =>
			{
				ActiveModalDialog = null;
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
	}

	private void ShowSaveDocument(SourceFileReference item, string pattern, bool openStream, Dispatcher dispatcher, PromptForStorageNameComplete promptComplete)
	{
		SaveDataDialog saveDataDialog = new SaveDataDialog(item.Name.ToString(), pattern, this, Project);
		saveDataDialog.PromptComplete = (bool ok, string s) =>
		{
			PromptComplete(ok, item, s, openStream, dispatcher, promptComplete);
		};
		IDocumentManager exportedValue = Host.GetExportedValue<IDocumentManager>();
		Document document = exportedValue.BindDocument(item);
		if (document == null)
		{
			return;
		}
		DependencyObject val = null;
		foreach (DocumentEditControl editor in document.Editors)
		{
			DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)editor);
			if (editSite != null)
			{
				val = (DependencyObject)(object)editor;
				break;
			}
		}
		ActiveModalDialog = saveDataDialog;
		saveDataDialog.ShowModal(val ?? Host.GetExportedValue<IUserInterface>().ActiveRootVisual, OnPromptClose, item);
	}

	private void PromptComplete(bool isOK, Element forWho, string storageName, bool openStream, Dispatcher dispatcher, PromptForStorageNameComplete promptComplete)
	{
		if (!isOK)
		{
			if (dispatcher != null)
			{
				dispatcher.BeginInvoke((Action)(() =>
				{
					promptComplete(null, null);
				}));
			}
			else
			{
				promptComplete(null, null);
			}
			return;
		}
		Stream fileStream = null;
		if (openStream)
		{
			if (forWho != null)
			{
				fileStream = BeginSave(forWho, storageName);
				if (promptComplete == null)
				{
					return;
				}
				List<FileStreamInfo> fileInfo = new List<FileStreamInfo>();
				fileInfo.Add(new FileStreamInfo(storageName, storageName, fileStream));
				if (dispatcher != null)
				{
					dispatcher.BeginInvoke((Action)(() =>
					{
						promptComplete(fileInfo, null);
					}));
				}
				else
				{
					promptComplete(fileInfo, null);
				}
			}
			else
			{
				OpenReadStream(storageName, dispatcher, (Stream s, Exception e) =>
				{
					List<FileStreamInfo> files = new List<FileStreamInfo>
					{
						new FileStreamInfo(storageName, storageName, s)
					};
					promptComplete(files, e);
				});
			}
		}
		else
		{
			if (promptComplete == null)
			{
				return;
			}
			List<FileStreamInfo> fileInfo2 = new List<FileStreamInfo>();
			fileInfo2.Add(new FileStreamInfo(storageName, storageName, fileStream));
			if (dispatcher != null)
			{
				dispatcher.BeginInvoke((Action)(() =>
				{
					promptComplete(fileInfo2, null);
				}));
			}
			else
			{
				promptComplete(fileInfo2, null);
			}
		}
	}

	private void OnPromptClose(BaseWindow who, object userState)
	{
		SaveDataDialog saveDataDialog = who as SaveDataDialog;
		Envoy envoy = userState as Envoy;
		if (saveDataDialog != null && envoy != null)
		{
			ActiveModalDialog = null;
			saveDataDialog.PromptComplete(saveDataDialog.DialogOK, saveDataDialog.FullFilename);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "ProjectProvider", Justification = "TODO")]
	protected override void InternalOpenReadStream(string name, OpenStreamComplete openComplete)
	{
		if (ProjectProvider != null)
		{
			ProjectProvider.ReadItemAsync(name, null, (ReadItemCompletedEventArgs args) =>
			{
				Stream stream = null;
				if (args.Error == null)
				{
					stream = args.Stream;
				}
				if (openComplete != null)
				{
					openComplete(stream, args.Error);
				}
			});
		}
		else if (openComplete != null)
		{
			openComplete(null, new InvalidOperationException("ProjectProvider not initialized"));
		}
	}

	public override Stream BeginSave(Element forWho, string name)
	{
		if (ProjectProvider != null)
		{
			IProjectItemSaveable projectItemSaveable = null;
			try
			{
				projectItemSaveable = ProjectProvider.BeginSaveItem(name);
			}
			catch (IsolatedStorageException)
			{
				return null;
			}
			return new WebItemSaveStream(projectItemSaveable, this);
		}
		return null;
	}

	public override void EndSave(Stream saveStream, Dispatcher dispatcher, SaveComplete saveComplete, SaveComplete commitComplete)
	{
		SaveComplete saveComplete2 = (bool success, Exception error) =>
		{
			if (saveComplete != null)
			{
				if (dispatcher != null)
				{
					dispatcher.BeginInvoke((Delegate)saveComplete, new object[2] { success, error });
				}
				else
				{
					saveComplete(success, error);
				}
			}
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
		};
		bool flag = false;
		if (ProjectProvider != null && saveStream is WebItemSaveStream webItemSaveStream)
		{
			webItemSaveStream.SaveAsync(null, saveComplete2);
			flag = true;
		}
		if (!flag)
		{
			saveComplete2(success: false, null);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "ProjectProvider", Justification = "TODO")]
	public override void DeleteProjectItem(Envoy projectItem, Dispatcher dispatcher, SaveComplete deleteComplete)
	{
		if (ProjectProvider != null)
		{
			if (projectItem is IReferencedFileProjectItem referencedFileProjectItem && !string.IsNullOrEmpty(referencedFileProjectItem.StoragePath))
			{
				ProjectProvider.DeleteItemAsync(referencedFileProjectItem.StoragePath, null, (DeleteItemCompletedEventArgs args) =>
				{
					if (deleteComplete != null)
					{
						bool flag = args.Error == null;
						if (dispatcher != null)
						{
							dispatcher.BeginInvoke((Delegate)deleteComplete, new object[2] { flag, args.Error });
						}
						else
						{
							deleteComplete(flag, args.Error);
						}
					}
				});
			}
			else if (deleteComplete != null)
			{
				deleteComplete(success: true, null);
			}
		}
		else if (deleteComplete != null)
		{
			deleteComplete(success: false, new InvalidOperationException("ProjectProvider not initialized"));
		}
	}

	public override void HandleError(string caption, Exception error)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		WebProjectError errorMessage = WebProjectErrorHelper.GetErrorMessage(error);
		NIMessageBox.Show(caption + ":\n\n" + errorMessage.Error + "\n\n" + errorMessage.Suggestions + "\n\n" + error.Message, caption, (MessageBoxButton)0);
	}
}
