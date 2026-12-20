using System;
using System.ComponentModel;
using NationalInstruments.Web.NiDotComServices.Base;
using NationalInstruments.Web.StorageServices.Project;
using NationalInstruments.Web.StorageServices.Restricted;

namespace NationalInstruments.Web.StorageServices.Internal;

internal class WebProjectServicesClient : ProjectServicesClient
{
	private IProjectService _projectService;

	protected WebClientArgs WebClientArgs => ClientArgs as WebClientArgs;

	public WebProjectServicesClient(ClientArgs clientArgs)
		: base(clientArgs)
	{
		_projectService = WebClientArgs.ProjectService;
	}

	public override void GetProjectsForCurrentUserAsync(object userState, Action<GetProjectsForCurrentUserCompletedEventArgs> callback)
	{
		AsyncOperation op = AsyncOperationManager.CreateOperation(null);
		_projectService.GetProjectsForCurrentUserAsync((ServiceCompletedArgs<ProjectsXml> svcCompletedArgs) =>
		{
			ProjectMetadata[] array = null;
			if (svcCompletedArgs.Result != null)
			{
				ProjectMetadataXml[] data = svcCompletedArgs.Result.Data;
				if (data != null)
				{
					array = new ProjectMetadata[data.Length];
					for (int i = 0; i < array.Length; i++)
					{
						array[i] = ProjectMetadata.FromProjectMetadataXml(data[i]);
					}
				}
				else
				{
					array = new ProjectMetadata[0];
				}
			}
			GetProjectsForCurrentUserCompletedEventArgs args = new GetProjectsForCurrentUserCompletedEventArgs(array, svcCompletedArgs.Error, canceled: false, userState);
			op.Post((object obj) =>
			{
				OnGetProjectsForCurrentUserCompleted(args, callback);
			}, null);
		});
	}

	public override void CreateProjectAsync(ProjectMetadata metadata, object userState, Action<CreateProjectCompletedEventArgs> callback)
	{
		AsyncOperation op = AsyncOperationManager.CreateOperation(null);
		ProjectMetadataXml metadata2 = ProjectMetadataXml.FromProjectMetadata(metadata);
		_projectService.CreateProjectAsync(metadata2, (ServiceCompletedArgs<StatusXml> svcCompletedArgs) =>
		{
			string projectId = null;
			if (svcCompletedArgs.Result != null)
			{
				projectId = svcCompletedArgs.Result.Resources[0].Id;
			}
			CreateProjectCompletedEventArgs args = new CreateProjectCompletedEventArgs(projectId, svcCompletedArgs.Error, canceled: false, userState);
			op.Post((object obj) =>
			{
				OnCreateProjectCompleted(args, callback);
			}, null);
		});
	}

	public override IProjectProvider CreateProjectProvider(string projectId)
	{
		return new WebProjectProvider(projectId, _projectService);
	}

	public override IReadOnlyProjectProvider CreateReadOnlyProjectProvider(string projectId)
	{
		return CreateProjectProvider(projectId);
	}
}
