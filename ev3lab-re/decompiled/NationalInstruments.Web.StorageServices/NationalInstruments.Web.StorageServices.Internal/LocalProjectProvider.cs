using System;
using System.ComponentModel;
using System.IO;
using System.IO.IsolatedStorage;
using System.Threading;
using NationalInstruments.Web.StorageServices.Project;

namespace NationalInstruments.Web.StorageServices.Internal;

internal class LocalProjectProvider : ProjectProviderBase
{
	public const string ProjectMetadataFileName = "ProjectMetadata.xml";

	private LocalProjectService _projectService;

	public override StorageType StorageType => StorageType.LocalStorage;

	public string ProjectMetadataPath => Path.Combine(ProjectID, "ProjectMetadata.xml");

	public LocalProjectProvider(string projectID, LocalProjectService projectService)
		: base(projectID)
	{
		_projectService = projectService;
	}

	public override void ReadMetadataAsync(object userState, Action<ReadMetadataCompletedEventArgs> callback)
	{
		_projectService.ValidateProjectDirectoryExists(ProjectID);
		AsyncOperation operation = AsyncOperationManager.CreateOperation(null);
		ThreadPool.QueueUserWorkItem((object state) =>
		{
			Exception error = null;
			ProjectMetadata metadata = null;
			try
			{
				metadata = _projectService.ReadMetadata(ProjectMetadataPath);
			}
			catch (IsolatedStorageException ex)
			{
				error = ex;
			}
			operation.PostOperationCompleted((object postState) =>
			{
				OnReadMetadataCompleted(new ReadMetadataCompletedEventArgs(metadata, error, canceled: false, userState), callback);
			}, null);
		});
	}

	public override void SaveMetadataAsync(ProjectMetadata metadata, object userState, Action<SaveMetadataCompletedEventArgs> callback)
	{
		if (metadata == null)
		{
			throw new ArgumentNullException("metadata");
		}
		_projectService.ValidateProjectDirectoryExists(ProjectID);
		AsyncOperation operation = AsyncOperationManager.CreateOperation(null);
		ThreadPool.QueueUserWorkItem((object state) =>
		{
			Exception error = null;
			try
			{
				_projectService.SaveMetadata(ProjectMetadataPath, metadata);
			}
			catch (IsolatedStorageException ex)
			{
				error = ex;
			}
			operation.PostOperationCompleted((object postState) =>
			{
				OnSaveMetadataCompleted(new SaveMetadataCompletedEventArgs(error, canceled: false, userState), callback);
			}, null);
		});
	}

	public override void DeleteAsync(object userState, Action<DeleteCompletedEventArgs> callback)
	{
		_projectService.ValidateProjectDirectoryExists(ProjectID);
		AsyncOperation operation = AsyncOperationManager.CreateOperation(null);
		ThreadPool.QueueUserWorkItem((object state) =>
		{
			Exception error = null;
			try
			{
				_projectService.DeleteAll(ProjectID);
			}
			catch (IsolatedStorageException ex)
			{
				error = ex;
			}
			operation.PostOperationCompleted((object postState) =>
			{
				OnDeleteCompleted(new DeleteCompletedEventArgs(error, canceled: false, userState), callback);
			}, null);
		});
	}

	public override void GetItemsAsync(object userState, Action<GetItemsCompletedEventArgs> completedAction, SynchronizationContext context)
	{
		_projectService.ValidateProjectDirectoryExists(ProjectID);
		ThreadPool.QueueUserWorkItem((object state) =>
		{
			Exception error = null;
			ProjectItemMetadata[] items = null;
			try
			{
				items = _projectService.GetItems(ProjectID);
			}
			catch (IsolatedStorageException ex)
			{
				error = ex;
			}
			context.Post((object postState) =>
			{
				completedAction(new GetItemsCompletedEventArgs(items, error, canceled: false, userState));
			}, null);
		});
	}

	public override void ReadItemAsyncCore(string id, object userState, Action<ReadItemCompletedEventArgs> completedAction, SynchronizationContext context)
	{
		_projectService.ValidateProjectDirectoryExists(ProjectID);
		ThreadPool.QueueUserWorkItem((object state) =>
		{
			Exception error = null;
			Stream stream = null;
			try
			{
				stream = _projectService.ReadItem(Path.Combine(ProjectID, id));
			}
			catch (IsolatedStorageException ex)
			{
				error = ex;
			}
			catch (FileNotFoundException ex2)
			{
				error = ex2;
			}
			context.Post((object postState) =>
			{
				completedAction(new ReadItemCompletedEventArgs(stream, error, canceled: false, userState));
			}, null);
		});
	}

	public override IProjectItemSaveable BeginSaveItemCore(string id, object userState)
	{
		_projectService.ValidateProjectDirectoryExists(ProjectID);
		return _projectService.BeginSaveItem(Path.Combine(ProjectID, id), userState);
	}

	public override void DeleteItemAsyncCore(string id, object userState, Action<DeleteItemCompletedEventArgs> callback)
	{
		_projectService.ValidateProjectDirectoryExists(ProjectID);
		AsyncOperation operation = AsyncOperationManager.CreateOperation(null);
		ThreadPool.QueueUserWorkItem((object state) =>
		{
			Exception error = null;
			try
			{
				_projectService.DeleteItem(Path.Combine(ProjectID, id));
			}
			catch (IsolatedStorageException ex)
			{
				error = ex;
			}
			operation.PostOperationCompleted((object postState) =>
			{
				OnDeleteItemCompleted(new DeleteItemCompletedEventArgs(error, canceled: false, userState), callback);
			}, null);
		});
	}

	public override void RenameItemAsyncCore(string srcId, string destId, object userState, Action<RenameItemCompletedEventArgs> callback)
	{
		_projectService.ValidateProjectDirectoryExists(ProjectID);
		AsyncOperation operation = AsyncOperationManager.CreateOperation(null);
		ThreadPool.QueueUserWorkItem((object state) =>
		{
			Exception error = null;
			try
			{
				_projectService.RenameItem(Path.Combine(ProjectID, srcId), Path.Combine(ProjectID, destId));
			}
			catch (IsolatedStorageException ex)
			{
				error = ex;
			}
			catch (FileNotFoundException ex2)
			{
				error = ex2;
			}
			operation.PostOperationCompleted((object postState) =>
			{
				OnRenameItemCompleted(new RenameItemCompletedEventArgs(error, canceled: false, userState), callback);
			}, null);
		});
	}
}
