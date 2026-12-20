using System;
using System.ComponentModel;
using System.IO;
using System.Threading;
using NationalInstruments.Web.NiDotComServices.Base;
using NationalInstruments.Web.StorageServices.Project;
using NationalInstruments.Web.StorageServices.Restricted;

namespace NationalInstruments.Web.StorageServices.Internal;

internal class WebProjectProvider : ProjectProviderBase
{
	private class WebStorageProjectItemSaveable : IProjectItemSaveable, IDisposable
	{
		private MemoryStream _stream;

		private IProjectService _projectService;

		private string _projectId;

		private string _itemId;

		private object _userState;

		public string ItemId => _itemId;

		public Stream Stream => _stream;

		public event EventHandler<SaveItemCompletedEventArgs> SaveCompleted;

		public WebStorageProjectItemSaveable(string projectId, string itemId, IProjectService projectService, object userState)
		{
			_projectService = projectService;
			_projectId = projectId;
			_itemId = itemId;
			_stream = new MemoryStream();
			_userState = userState;
		}

		public void SaveAsync()
		{
			SaveAsync(null);
		}

		public void SaveAsync(Action<SaveItemCompletedEventArgs> callback)
		{
			AsyncOperation op = AsyncOperationManager.CreateOperation(null);
			_projectService.PutProjectItemAsync(_projectId, _itemId, _stream.ToArray(), (ServiceCompletedArgs<bool> svcCompletedArgs) =>
			{
				SaveItemCompletedEventArgs itemArgs = new SaveItemCompletedEventArgs(svcCompletedArgs.Error, canceled: false, _userState);
				op.Post((object obj) =>
				{
					OnSaveCompleted(itemArgs, callback);
				}, null);
			});
		}

		private void OnSaveCompleted(SaveItemCompletedEventArgs args, Action<SaveItemCompletedEventArgs> callback)
		{
			callback?.Invoke(args);
			if (SaveCompleted != null)
			{
				SaveCompleted(this, args);
			}
		}

		public void Dispose()
		{
			if (_stream != null)
			{
				_stream.Dispose();
			}
			GC.SuppressFinalize(this);
		}
	}

	private IProjectService _projectService;

	public override StorageType StorageType => StorageType.WebStorage;

	public WebProjectProvider(string projectId, IProjectService projectService)
		: base(projectId)
	{
		_projectService = projectService;
	}

	public override void ReadMetadataAsync(object userState, Action<ReadMetadataCompletedEventArgs> callback)
	{
		AsyncOperation op = AsyncOperationManager.CreateOperation(null);
		_projectService.ReadProjectAsync(ProjectID, (ServiceCompletedArgs<ProjectMetadataXml> svcCompletedArgs) =>
		{
			ProjectMetadata metadata = ProjectMetadata.FromProjectMetadataXml(svcCompletedArgs.Result);
			ReadMetadataCompletedEventArgs args = new ReadMetadataCompletedEventArgs(metadata, svcCompletedArgs.Error, canceled: false, userState);
			op.Post((object obj) =>
			{
				OnReadMetadataCompleted(args, callback);
			}, null);
		});
	}

	public override void SaveMetadataAsync(ProjectMetadata metadata, object userState, Action<SaveMetadataCompletedEventArgs> callback)
	{
		if (metadata == null)
		{
			throw new ArgumentNullException("metadata");
		}
		AsyncOperation op = AsyncOperationManager.CreateOperation(null);
		ProjectMetadataXml metadata2 = ProjectMetadataXml.FromProjectMetadata(metadata);
		_projectService.UpdateProjectAsync(ProjectID, metadata2, (ServiceCompletedArgs<bool> svcCompletedArgs) =>
		{
			SaveMetadataCompletedEventArgs args = new SaveMetadataCompletedEventArgs(svcCompletedArgs.Error, canceled: false, userState);
			op.Post((object obj) =>
			{
				OnSaveMetadataCompleted(args, callback);
			}, null);
		});
	}

	public override void DeleteAsync(object userState, Action<DeleteCompletedEventArgs> callback)
	{
		AsyncOperation op = AsyncOperationManager.CreateOperation(null);
		_projectService.DeleteProjectAsync(ProjectID, (ServiceCompletedArgs<bool> svcCompletedArgs) =>
		{
			DeleteCompletedEventArgs args = new DeleteCompletedEventArgs(svcCompletedArgs.Error, canceled: false, userState);
			op.Post((object obj) =>
			{
				OnDeleteCompleted(args, callback);
			}, null);
		});
	}

	public override void GetItemsAsync(object userState, Action<GetItemsCompletedEventArgs> completedAction, SynchronizationContext context)
	{
		_projectService.GetProjectItemsAsync(ProjectID, (ServiceCompletedArgs<ProjectItemMetadataXml[]> svcCompletedArgs) =>
		{
			ProjectItemMetadataXml[] result = svcCompletedArgs.Result;
			ProjectItemMetadata[] array = null;
			if (result != null)
			{
				array = new ProjectItemMetadata[result.Length];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = ProjectItemMetadata.FromProjectItemMetadataXml(result[i]);
				}
			}
			GetItemsCompletedEventArgs args = new GetItemsCompletedEventArgs(array, svcCompletedArgs.Error, canceled: false, userState);
			context.Post((object obj) =>
			{
				completedAction(args);
			}, null);
		});
	}

	public override void ReadItemAsyncCore(string id, object userState, Action<ReadItemCompletedEventArgs> completedAction, SynchronizationContext context)
	{
		_projectService.ReadProjectItemAsync(ProjectID, id, (ServiceCompletedArgs<Stream> svcCompletedArgs) =>
		{
			ReadItemCompletedEventArgs args = new ReadItemCompletedEventArgs(svcCompletedArgs.Result, svcCompletedArgs.Error, canceled: false, userState);
			context.Post((object obj) =>
			{
				completedAction(args);
			}, null);
		});
	}

	public override IProjectItemSaveable BeginSaveItemCore(string id, object userState)
	{
		return new WebStorageProjectItemSaveable(ProjectID, id, _projectService, userState);
	}

	public override void DeleteItemAsyncCore(string id, object userState, Action<DeleteItemCompletedEventArgs> callback)
	{
		AsyncOperation op = AsyncOperationManager.CreateOperation(null);
		_projectService.DeleteProjectItemAsync(ProjectID, id, (ServiceCompletedArgs<bool> svcCompletedArgs) =>
		{
			DeleteItemCompletedEventArgs args = new DeleteItemCompletedEventArgs(svcCompletedArgs.Error, canceled: false, userState);
			op.Post((object obj) =>
			{
				OnDeleteItemCompleted(args, callback);
			}, null);
		});
	}

	public override void RenameItemAsyncCore(string srcId, string destId, object userState, Action<RenameItemCompletedEventArgs> callback)
	{
		AsyncOperation op = AsyncOperationManager.CreateOperation(null);
		_projectService.RenameProjectItemAsync(ProjectID, srcId, destId, (ServiceCompletedArgs<bool> svcCompletedArgs) =>
		{
			RenameItemCompletedEventArgs args = new RenameItemCompletedEventArgs(svcCompletedArgs.Error, canceled: false, userState);
			op.Post((object obj) =>
			{
				OnRenameItemCompleted(args, callback);
			}, null);
		});
	}
}
