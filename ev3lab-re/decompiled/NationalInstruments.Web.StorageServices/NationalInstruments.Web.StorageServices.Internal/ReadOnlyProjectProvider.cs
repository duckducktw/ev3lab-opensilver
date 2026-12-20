using System;
using System.ComponentModel;
using System.IO;
using System.Threading;
using NationalInstruments.Web.StorageServices.Project;

namespace NationalInstruments.Web.StorageServices.Internal;

internal abstract class ReadOnlyProjectProvider : IReadOnlyProjectProvider
{
	private class FreeSynchronizationContext : SynchronizationContext
	{
		public override void Post(SendOrPostCallback d, object state)
		{
			d(state);
		}

		public override void Send(SendOrPostCallback d, object state)
		{
			d(state);
		}
	}

	private string _projectId;

	private bool _validateIds;

	public string ProjectID => _projectId;

	public abstract StorageType StorageType { get; }

	public event EventHandler<ReadMetadataCompletedEventArgs> ReadMetadataCompleted;

	public event EventHandler<ExportToZipCompletedEventArgs> ExportToZipCompleted;

	public event EventHandler<GetItemsCompletedEventArgs> GetItemsCompleted;

	public event EventHandler<ReadItemCompletedEventArgs> ReadItemCompleted;

	public event EventHandler<CopyToCompletedEventArgs> CopyToCompleted;

	public ReadOnlyProjectProvider(string projectID)
		: this(projectID, validateIds: true)
	{
	}

	public ReadOnlyProjectProvider(string projectID, bool validateIds)
	{
		if (projectID == null)
		{
			throw new ArgumentNullException("projectID");
		}
		if (string.IsNullOrEmpty(projectID))
		{
			throw new ArgumentException("projectID cannot be empty");
		}
		_projectId = projectID;
		_validateIds = validateIds;
	}

	public void CopyToAsync(IProjectProvider provider)
	{
		CopyToAsync(provider, null);
	}

	public void CopyToAsync(IProjectProvider provider, object userState)
	{
		CopyToAsync(provider, userState, null);
	}

	public void CopyToAsync(IProjectProvider provider, Action<CopyToCompletedEventArgs> callback)
	{
		CopyToAsync(provider, null, callback);
	}

	public void CopyToAsync(IProjectProvider provider, object userState, Action<CopyToCompletedEventArgs> callback)
	{
		if (provider == null)
		{
			throw new ArgumentNullException("provider");
		}
		AsyncOperation operation = AsyncOperationManager.CreateOperation(userState);
		Action<AsyncOperation, Exception> onError = (AsyncOperation op, Exception err) =>
		{
			op.PostOperationCompleted((object obj) =>
			{
				OnCopyToCompleted(new CopyToCompletedEventArgs(err, canceled: false, operation.UserSuppliedState), callback);
			}, null);
		};
		Action<AsyncOperation> onSuccess = (AsyncOperation op) =>
		{
			op.PostOperationCompleted((object obj) =>
			{
				OnCopyToCompleted(new CopyToCompletedEventArgs(null, canceled: false, operation.UserSuppliedState), callback);
			}, null);
		};
		CopyToAsync(provider, operation, onSuccess, onError);
	}

	private void CopyToAsync(IProjectProvider provider, AsyncOperation operation, Action<AsyncOperation> onSuccess, Action<AsyncOperation, Exception> onError)
	{
		ThreadPool.QueueUserWorkItem((object obj) =>
		{
			GetItemsAsync(null, (GetItemsCompletedEventArgs args) =>
			{
				if (args.Error != null)
				{
					onError(operation, args.Error);
				}
				else
				{
					ProjectItemMetadata[] items = args.GetItems();
					int count = items.Length;
					object lockObject = new object();
					bool hadError = false;
					ProjectItemMetadata[] array = items;
					foreach (ProjectItemMetadata projectItemMetadata in array)
					{
						ReadItemAsync(projectItemMetadata.Id, projectItemMetadata.Id, (ReadItemCompletedEventArgs itemArgs) =>
						{
							if (!hadError)
							{
								if (itemArgs.Error != null)
								{
									hadError = true;
									onError(operation, itemArgs.Error);
								}
								else
								{
									IProjectItemSaveable projectItemSaveable = provider.BeginSaveItem(itemArgs.UserState.ToString());
									byte[] array2 = new byte[itemArgs.Stream.Length];
									itemArgs.Stream.Read(array2, 0, array2.Length);
									Exception ex = null;
									try
									{
										projectItemSaveable.Stream.Write(array2, 0, array2.Length);
									}
									catch (IOException ex2)
									{
										ex = ex2;
									}
									if (ex != null)
									{
										hadError = true;
										onError(operation, ex);
									}
									else
									{
										projectItemSaveable.SaveAsync((SaveItemCompletedEventArgs saveArgs) =>
										{
											if (saveArgs.Error == null)
											{
												lock (lockObject)
												{
													count--;
													if (count == 0)
													{
														onSuccess(operation);
													}
													return;
												}
											}
											hadError = true;
											onError(operation, saveArgs.Error);
										});
									}
								}
							}
						}, new FreeSynchronizationContext());
					}
				}
			}, new FreeSynchronizationContext());
		}, null);
	}

	public void ReadMetadataAsync()
	{
		ReadMetadataAsync(null);
	}

	public void ReadMetadataAsync(object userState)
	{
		ReadMetadataAsync(userState, null);
	}

	public void ReadMetadataAsync(Action<ReadMetadataCompletedEventArgs> callback)
	{
		ReadMetadataAsync(null, callback);
	}

	public abstract void ReadMetadataAsync(object userState, Action<ReadMetadataCompletedEventArgs> callback);

	public void GetItemsAsync()
	{
		GetItemsAsync(null);
	}

	public void GetItemsAsync(object userState)
	{
		GetItemsAsync(userState, null);
	}

	public void GetItemsAsync(Action<GetItemsCompletedEventArgs> callback)
	{
		GetItemsAsync(null, callback);
	}

	public void GetItemsAsync(object userState, Action<GetItemsCompletedEventArgs> callback)
	{
		AsyncOperation asyncOperation = AsyncOperationManager.CreateOperation(null);
		GetItemsAsync(userState, (GetItemsCompletedEventArgs args) =>
		{
			OnGetItemsCompleted(args, callback);
		}, asyncOperation.SynchronizationContext);
	}

	public abstract void GetItemsAsync(object userState, Action<GetItemsCompletedEventArgs> callback, SynchronizationContext context);

	protected static void ValidateId(string id)
	{
		if (id == null)
		{
			throw new ArgumentNullException("id");
		}
		if (string.IsNullOrEmpty(id))
		{
			throw new ArgumentException("id cannot be empty");
		}
		if (!ProjectServicesClient.IsValidItemIdentifier(id, checkExtension: true))
		{
			throw new ArgumentException("id is not valid");
		}
	}

	public void ReadItemAsync(string id)
	{
		ReadItemAsync(id, null);
	}

	public void ReadItemAsync(string id, object userState)
	{
		ReadItemAsync(id, userState, null);
	}

	public void ReadItemAsync(string id, Action<ReadItemCompletedEventArgs> callback)
	{
		ReadItemAsync(id, null, callback);
	}

	public void ReadItemAsync(string id, object userState, Action<ReadItemCompletedEventArgs> callback)
	{
		AsyncOperation asyncOperation = AsyncOperationManager.CreateOperation(null);
		ReadItemAsync(id, userState, (ReadItemCompletedEventArgs args) =>
		{
			OnReadItemCompleted(args, callback);
		}, asyncOperation.SynchronizationContext);
	}

	public void ReadItemAsync(string id, object userState, Action<ReadItemCompletedEventArgs> completedAction, SynchronizationContext context)
	{
		if (_validateIds)
		{
			ValidateId(id);
		}
		ReadItemAsyncCore(id, userState, completedAction, context);
	}

	public abstract void ReadItemAsyncCore(string id, object userState, Action<ReadItemCompletedEventArgs> completedAction, SynchronizationContext context);

	public void ExportToZipAsync()
	{
		ExportToZipAsync(null);
	}

	public void ExportToZipAsync(object userState)
	{
		ExportToZipAsync(userState, null);
	}

	public void ExportToZipAsync(Action<ExportToZipCompletedEventArgs> callback)
	{
		ExportToZipAsync(null, callback);
	}

	public void ExportToZipAsync(object userState, Action<ExportToZipCompletedEventArgs> callback)
	{
		AsyncOperation operation = AsyncOperationManager.CreateOperation(userState);
		Action<AsyncOperation, Exception> onError = (AsyncOperation op, Exception err) =>
		{
			op.PostOperationCompleted((object obj) =>
			{
				OnExportToZipCompleted(new ExportToZipCompletedEventArgs(null, err, canceled: false, operation.UserSuppliedState), callback);
			}, null);
		};
		Action<AsyncOperation, byte[]> onSuccess = (AsyncOperation op, byte[] zipData) =>
		{
			op.PostOperationCompleted((object obj) =>
			{
				OnExportToZipCompleted(new ExportToZipCompletedEventArgs(zipData, null, canceled: false, operation.UserSuppliedState), callback);
			}, null);
		};
		this.CreateProjectBundle(operation, onSuccess, onError);
	}

	protected virtual void OnReadMetadataCompleted(ReadMetadataCompletedEventArgs e, Action<ReadMetadataCompletedEventArgs> callback)
	{
		callback?.Invoke(e);
		if (ReadMetadataCompleted != null)
		{
			ReadMetadataCompleted(this, e);
		}
	}

	protected virtual void OnGetItemsCompleted(GetItemsCompletedEventArgs e, Action<GetItemsCompletedEventArgs> callback)
	{
		callback?.Invoke(e);
		if (GetItemsCompleted != null)
		{
			GetItemsCompleted(this, e);
		}
	}

	protected virtual void OnReadItemCompleted(ReadItemCompletedEventArgs e, Action<ReadItemCompletedEventArgs> callback)
	{
		callback?.Invoke(e);
		if (ReadItemCompleted != null)
		{
			ReadItemCompleted(this, e);
		}
	}

	protected virtual void OnExportToZipCompleted(ExportToZipCompletedEventArgs e, Action<ExportToZipCompletedEventArgs> callback)
	{
		callback?.Invoke(e);
		if (ExportToZipCompleted != null)
		{
			ExportToZipCompleted(this, e);
		}
	}

	protected virtual void OnCopyToCompleted(CopyToCompletedEventArgs e, Action<CopyToCompletedEventArgs> callback)
	{
		callback?.Invoke(e);
		if (CopyToCompleted != null)
		{
			CopyToCompleted(this, e);
		}
	}
}
