using System;
using System.ComponentModel;
using System.Globalization;
using System.IO.IsolatedStorage;
using System.Threading;
using NationalInstruments.Web.StorageServices.Project;
using NationalInstruments.Web.StorageServices.Quota;

namespace NationalInstruments.Web.StorageServices.Internal;

internal class LocalProjectServicesClient : ProjectServicesClient, IQuotaIncrease, IQuota
{
	public const string ProjectIDPostFix = "Web";

	private LocalProjectService _projectService;

	protected LocalClientArgs LocalClientArgs => ClientArgs as LocalClientArgs;

	public event EventHandler<GetQuotaCompletedEventArgs> GetQuotaCompleted;

	public LocalProjectServicesClient(ClientArgs clientArgs)
		: base(clientArgs)
	{
		_projectService = LocalProjectService.LocalStorage;
	}

	public override void GetProjectsForCurrentUserAsync(object userState, Action<GetProjectsForCurrentUserCompletedEventArgs> callback)
	{
		AsyncOperation operation = AsyncOperationManager.CreateOperation(userState);
		ThreadPool.QueueUserWorkItem((object state) =>
		{
			Exception error = null;
			ProjectMetadata[] projects = null;
			try
			{
				projects = _projectService.GetProjects();
			}
			catch (IsolatedStorageException ex)
			{
				error = ex;
			}
			operation.PostOperationCompleted((object postState) =>
			{
				OnGetProjectsForCurrentUserCompleted(new GetProjectsForCurrentUserCompletedEventArgs(projects, error, canceled: false, userState), callback);
			}, null);
		});
	}

	public override void CreateProjectAsync(ProjectMetadata metadata, object userState, Action<CreateProjectCompletedEventArgs> callback)
	{
		string timestamp = DateTime.Now.Ticks.ToString(CultureInfo.InvariantCulture) + "Web";
		metadata.Id = timestamp;
		AsyncOperation operation = AsyncOperationManager.CreateOperation(userState);
		ThreadPool.QueueUserWorkItem((object state) =>
		{
			Exception error = null;
			try
			{
				_projectService.CreateProject(timestamp, metadata);
			}
			catch (IsolatedStorageException ex)
			{
				error = ex;
			}
			operation.PostOperationCompleted((object postState) =>
			{
				OnCreateProjectCompleted(new CreateProjectCompletedEventArgs(timestamp, error, canceled: false, userState), callback);
			}, state);
		});
	}

	public override IProjectProvider CreateProjectProvider(string projectId)
	{
		return new LocalProjectProvider(projectId, _projectService);
	}

	public override IReadOnlyProjectProvider CreateReadOnlyProjectProvider(string projectId)
	{
		return CreateProjectProvider(projectId);
	}

	public void IncreaseQuota(long bytes)
	{
		_projectService.IncreaseQuota(bytes);
	}

	public void GetQuotaAsync(object userState)
	{
		AsyncOperation operation = AsyncOperationManager.CreateOperation(userState);
		ThreadPool.QueueUserWorkItem((object state) =>
		{
			Exception error = null;
			long totalBytes = 0L;
			long availableBytes = 0L;
			try
			{
				totalBytes = _projectService.GetTotalQuotaBytes();
				availableBytes = _projectService.GetAvailableQuotaBytes();
			}
			catch (IsolatedStorageException ex)
			{
				error = ex;
			}
			operation.PostOperationCompleted((object postState) =>
			{
				if (GetQuotaCompleted != null)
				{
					GetQuotaCompleted(this, new GetQuotaCompletedEventArgs(availableBytes, totalBytes - availableBytes, totalBytes, error, cancelled: false, userState));
				}
			}, null);
		});
	}
}
