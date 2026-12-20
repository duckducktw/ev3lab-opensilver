using System;
using NationalInstruments.Web.StorageServices.Project;

namespace NationalInstruments.Web.StorageServices.Internal;

internal abstract class ProjectProviderBase : ReadOnlyProjectProvider, IProjectProvider, IReadOnlyProjectProvider
{
	public event EventHandler<SaveMetadataCompletedEventArgs> SaveMetadataCompleted;

	public event EventHandler<DeleteCompletedEventArgs> DeleteCompleted;

	public event EventHandler<DeleteItemCompletedEventArgs> DeleteItemCompleted;

	public event EventHandler<RenameItemCompletedEventArgs> RenameItemCompleted;

	public ProjectProviderBase(string projectID)
		: base(projectID)
	{
	}

	public void SaveMetadataAsync(ProjectMetadata metadata)
	{
		if (metadata == null)
		{
			throw new ArgumentNullException("metadata");
		}
		SaveMetadataAsync(metadata, null);
	}

	public void SaveMetadataAsync(ProjectMetadata metadata, object userState)
	{
		if (metadata == null)
		{
			throw new ArgumentNullException("metadata");
		}
		SaveMetadataAsync(metadata, userState, null);
	}

	public void SaveMetadataAsync(ProjectMetadata metadata, Action<SaveMetadataCompletedEventArgs> callback)
	{
		if (metadata == null)
		{
			throw new ArgumentNullException("metadata");
		}
		SaveMetadataAsync(metadata, null, callback);
	}

	public abstract void SaveMetadataAsync(ProjectMetadata metadata, object userState, Action<SaveMetadataCompletedEventArgs> callback);

	public void DeleteAsync()
	{
		DeleteAsync(null);
	}

	public void DeleteAsync(object userState)
	{
		DeleteAsync(userState, null);
	}

	public void DeleteAsync(Action<DeleteCompletedEventArgs> callback)
	{
		DeleteAsync(null, callback);
	}

	public abstract void DeleteAsync(object userState, Action<DeleteCompletedEventArgs> callback);

	public IProjectItemSaveable BeginSaveItem(string id)
	{
		return BeginSaveItem(id, null);
	}

	public IProjectItemSaveable BeginSaveItem(string id, object userState)
	{
		ReadOnlyProjectProvider.ValidateId(id);
		return BeginSaveItemCore(id, userState);
	}

	public abstract IProjectItemSaveable BeginSaveItemCore(string id, object userState);

	public void DeleteItemAsync(string id)
	{
		DeleteItemAsync(id, null, null);
	}

	public void DeleteItemAsync(string id, object userState)
	{
		DeleteItemAsync(id, userState, null);
	}

	public void DeleteItemAsync(string id, Action<DeleteItemCompletedEventArgs> callback)
	{
		DeleteItemAsync(id, null, callback);
	}

	public void DeleteItemAsync(string id, object userState, Action<DeleteItemCompletedEventArgs> callback)
	{
		ReadOnlyProjectProvider.ValidateId(id);
		DeleteItemAsyncCore(id, userState, callback);
	}

	public abstract void DeleteItemAsyncCore(string id, object userState, Action<DeleteItemCompletedEventArgs> callback);

	public void RenameItemAsync(string srcId, string destId)
	{
		RenameItemAsync(srcId, destId, null, null);
	}

	public void RenameItemAsync(string srcId, string destId, object userState)
	{
		RenameItemAsync(srcId, destId, userState, null);
	}

	public void RenameItemAsync(string srcId, string destId, Action<RenameItemCompletedEventArgs> callback)
	{
		RenameItemAsync(srcId, destId, null, callback);
	}

	public void RenameItemAsync(string srcId, string destId, object userState, Action<RenameItemCompletedEventArgs> callback)
	{
		ReadOnlyProjectProvider.ValidateId(srcId);
		ReadOnlyProjectProvider.ValidateId(destId);
		RenameItemAsyncCore(srcId, destId, userState, callback);
	}

	public abstract void RenameItemAsyncCore(string srcId, string destId, object userState, Action<RenameItemCompletedEventArgs> callback);

	public override bool Equals(object value)
	{
		IProjectProvider projectProvider = value as IProjectProvider;
		ProjectProviderBase projectProviderBase = value as ProjectProviderBase;
		if (projectProvider != null && projectProviderBase != null && value.GetType().Equals(GetType()))
		{
			return ProjectID == projectProviderBase.ProjectID;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return GetType().GetHashCode() ^ ProjectID.GetHashCode();
	}

	protected virtual void OnSaveMetadataCompleted(SaveMetadataCompletedEventArgs e, Action<SaveMetadataCompletedEventArgs> callback)
	{
		callback?.Invoke(e);
		if (SaveMetadataCompleted != null)
		{
			SaveMetadataCompleted(this, e);
		}
	}

	protected virtual void OnDeleteCompleted(DeleteCompletedEventArgs e, Action<DeleteCompletedEventArgs> callback)
	{
		callback?.Invoke(e);
		if (DeleteCompleted != null)
		{
			DeleteCompleted(this, e);
		}
	}

	protected virtual void OnDeleteItemCompleted(DeleteItemCompletedEventArgs e, Action<DeleteItemCompletedEventArgs> callback)
	{
		callback?.Invoke(e);
		if (DeleteItemCompleted != null)
		{
			DeleteItemCompleted(this, e);
		}
	}

	protected virtual void OnRenameItemCompleted(RenameItemCompletedEventArgs e, Action<RenameItemCompletedEventArgs> callback)
	{
		callback?.Invoke(e);
		if (RenameItemCompleted != null)
		{
			RenameItemCompleted(this, e);
		}
	}
}
