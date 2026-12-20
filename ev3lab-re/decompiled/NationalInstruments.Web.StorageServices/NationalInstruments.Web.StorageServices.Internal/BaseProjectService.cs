using System;
using System.IO;
using NationalInstruments.Web.NiDotComServices;
using NationalInstruments.Web.NiDotComServices.Auth;
using NationalInstruments.Web.NiDotComServices.Base;
using NationalInstruments.Web.NiDotComServices.Endpoints;
using NationalInstruments.Web.StorageServices.Restricted;

namespace NationalInstruments.Web.StorageServices.Internal;

internal abstract class BaseProjectService : IProjectService
{
	protected abstract class ProjectServiceCall<T> : NiServiceCall<T>
	{
		protected ProjectServiceCall(ServiceState serviceState, IEndpointService endpointService, IAuthService authService)
			: base(serviceState)
		{
			PreValidateHandlers.Add(new EndpointPreValidate("projects", endpointService, serviceState));
			PreValidateHandlers.Add(new AuthPreValidate(authService, serviceState));
			ServiceRetryHandlers.Add(new AuthServiceRetry<T>(authService, serviceState));
		}
	}

	protected abstract class BaseGetProjectsForCurrentUserCall : ProjectServiceCall<ProjectsXml>
	{
		protected BaseGetProjectsForCurrentUserCall(ServiceState serviceState, IEndpointService endpointService, IAuthService authService)
			: base(serviceState, endpointService, authService)
		{
		}

		protected override void DoService(ServiceCompletedAction<ProjectsXml> onComplete)
		{
			IServiceRequest serviceRequest = CreateRequest();
			serviceRequest.GetResponseStreamAsync((Stream stream, Exception error) =>
			{
				ProjectsXml result = NiServiceHelpers.DeserializeXmlFromStream<ProjectsXml>(stream, out var error2);
				onComplete(new ServiceCompletedArgs<ProjectsXml>(result, error ?? error2, cancelled: false, null));
			});
		}
	}

	protected abstract class BaseCreateProjectCall : ProjectServiceCall<StatusXml>
	{
		protected ProjectMetadataXml Metadata { get; set; }

		protected BaseCreateProjectCall(ProjectMetadataXml metadata, ServiceState serviceState, IEndpointService endpointService, IAuthService authService)
			: base(serviceState, endpointService, authService)
		{
			Metadata = metadata;
		}

		protected override void DoService(ServiceCompletedAction<StatusXml> onComplete)
		{
			IServiceRequest svcCall = CreateRequest();
			svcCall.GetRequestStreamAsync((Stream reqStream, Exception reqError) =>
			{
				NiServiceHelpers.SerializeXmlToStream(reqStream, Metadata, out var error);
				if (reqError == null && error == null)
				{
					svcCall.GetResponseStreamAsync((Stream respStream, Exception respError) =>
					{
						StatusXml result = NiServiceHelpers.DeserializeXmlFromStream<StatusXml>(respStream, out var error2);
						onComplete(new ServiceCompletedArgs<StatusXml>(result, respError ?? error2, cancelled: false, null));
					});
				}
				else
				{
					onComplete(new ServiceCompletedArgs<StatusXml>(null, reqError ?? error, cancelled: false, null));
				}
			});
		}
	}

	protected abstract class BaseReadProjectCall : ProjectServiceCall<ProjectMetadataXml>
	{
		protected string ProjectId { get; set; }

		protected BaseReadProjectCall(string projectId, ServiceState serviceState, IEndpointService endpointService, IAuthService authService)
			: base(serviceState, endpointService, authService)
		{
			ProjectId = projectId;
		}

		protected override void DoService(ServiceCompletedAction<ProjectMetadataXml> onComplete)
		{
			IServiceRequest serviceRequest = CreateRequest();
			serviceRequest.GetResponseStreamAsync((Stream stream, Exception error) =>
			{
				ProjectMetadataXml result = NiServiceHelpers.DeserializeXmlFromStream<ProjectMetadataXml>(stream, out var error2);
				onComplete(new ServiceCompletedArgs<ProjectMetadataXml>(result, error ?? error2, cancelled: false, null));
			});
		}
	}

	protected abstract class BaseUpdateProjectCall : ProjectServiceCall<bool>
	{
		protected string ProjectId { get; set; }

		protected ProjectMetadataXml Metadata { get; set; }

		protected BaseUpdateProjectCall(string projectId, ProjectMetadataXml metadata, ServiceState serviceState, IEndpointService endpointService, IAuthService authService)
			: base(serviceState, endpointService, authService)
		{
			ProjectId = projectId;
			Metadata = metadata;
		}

		protected override void DoService(ServiceCompletedAction<bool> onComplete)
		{
			IServiceRequest svcCall = CreateRequest();
			svcCall.GetRequestStreamAsync((Stream reqStream, Exception reqError) =>
			{
				NiServiceHelpers.SerializeXmlToStream(reqStream, Metadata, out var error);
				if (reqError == null && error == null)
				{
					svcCall.GetResponseStreamAsync((Stream respStream, Exception respError) =>
					{
						NiServiceHelpers.DeserializeXmlFromStream<StatusXml>(respStream, out var error2);
						onComplete(new ServiceCompletedArgs<bool>(respError == null && error2 == null, respError ?? error2, cancelled: false, null));
					});
				}
				else
				{
					onComplete(new ServiceCompletedArgs<bool>(result: false, reqError ?? error, cancelled: false, null));
				}
			});
		}
	}

	protected abstract class BaseDeleteProjectCall : ProjectServiceCall<bool>
	{
		protected string ProjectId { get; set; }

		protected BaseDeleteProjectCall(string projectId, ServiceState serviceState, IEndpointService endpointService, IAuthService authService)
			: base(serviceState, endpointService, authService)
		{
			ProjectId = projectId;
		}

		protected override void DoService(ServiceCompletedAction<bool> onComplete)
		{
			IServiceRequest serviceRequest = CreateRequest();
			serviceRequest.GetResponseStreamAsync((Stream stream, Exception error) =>
			{
				NiServiceHelpers.DeserializeXmlFromStream<StatusXml>(stream, out var error2);
				onComplete(new ServiceCompletedArgs<bool>(error == null && error2 == null, error ?? error2, cancelled: false, null));
			});
		}
	}

	protected abstract class BaseGetProjectItemsCall : ProjectServiceCall<ProjectItemMetadataXml[]>
	{
		protected string ProjectId { get; set; }

		protected BaseGetProjectItemsCall(string projectId, ServiceState serviceState, IEndpointService endpointService, IAuthService authService)
			: base(serviceState, endpointService, authService)
		{
			ProjectId = projectId;
		}

		protected override void DoService(ServiceCompletedAction<ProjectItemMetadataXml[]> onComplete)
		{
			IServiceRequest serviceRequest = CreateRequest();
			serviceRequest.GetResponseStreamAsync((Stream stream, Exception error) =>
			{
				ProjectItemMetadataXml[] result = null;
				ProjectItemsXml projectItemsXml = NiServiceHelpers.DeserializeXmlFromStream<ProjectItemsXml>(stream, out var error2);
				if (projectItemsXml != null)
				{
					if (projectItemsXml.Items == null)
					{
						projectItemsXml.Items = new ProjectItemMetadataXml[0];
					}
					ProjectItemMetadataXml[] items = projectItemsXml.Items;
					foreach (ProjectItemMetadataXml projectItemMetadataXml in items)
					{
						if (projectItemMetadataXml.Id.StartsWith("/", StringComparison.Ordinal))
						{
							projectItemMetadataXml.Id = projectItemMetadataXml.Id.Substring(1);
						}
					}
					result = projectItemsXml.Items;
				}
				onComplete(new ServiceCompletedArgs<ProjectItemMetadataXml[]>(result, error ?? error2, cancelled: false, null));
			});
		}
	}

	protected abstract class BasePutProjectItemCall : ProjectServiceCall<bool>
	{
		protected string ProjectId { get; set; }

		protected string ItemId { get; set; }

		protected byte[] ItemData { get; set; }

		protected BasePutProjectItemCall(string projectId, string itemId, byte[] itemData, ServiceState serviceState, IEndpointService endpointService, IAuthService authService)
			: base(serviceState, endpointService, authService)
		{
			ProjectId = projectId;
			ItemId = itemId;
			ItemData = itemData;
		}

		protected override void DoService(ServiceCompletedAction<bool> onComplete)
		{
			IServiceRequest svcCall = CreateRequest();
			svcCall.GetRequestStreamAsync((Stream reqStream, Exception reqError) =>
			{
				ServiceException ex = null;
				if (reqStream != null)
				{
					if (reqStream.CanWrite)
					{
						try
						{
							reqStream.Write(ItemData, 0, ItemData.Length);
							reqStream.Close();
						}
						catch (IOException innerException)
						{
							ex = new ServiceException("Error writing to input stream", innerException, ErrorCode.InternalError);
						}
					}
					else
					{
						ex = new ServiceException("Cannot write to input stream", ErrorCode.InternalError);
					}
				}
				reqError = reqError ?? ex;
				if (reqError == null)
				{
					svcCall.GetResponseStreamAsync((Stream respStream, Exception respError) =>
					{
						NiServiceHelpers.DeserializeXmlFromStream<StatusXml>(respStream, out var error);
						onComplete(new ServiceCompletedArgs<bool>(respError == null && error == null, respError ?? error, cancelled: false, null));
					});
				}
				else
				{
					onComplete(new ServiceCompletedArgs<bool>(result: false, reqError, cancelled: false, null));
				}
			});
		}
	}

	protected abstract class BaseRenameProjectItemCall : ProjectServiceCall<bool>
	{
		protected string ProjectId { get; set; }

		protected string SrcItemId { get; set; }

		protected string DestItemId { get; set; }

		protected BaseRenameProjectItemCall(string projectId, string srcItemId, string destItemId, ServiceState serviceState, IEndpointService endpointService, IAuthService authService)
			: base(serviceState, endpointService, authService)
		{
			ProjectId = projectId;
			SrcItemId = srcItemId;
			DestItemId = destItemId;
		}

		protected override void DoService(ServiceCompletedAction<bool> onComplete)
		{
			IServiceRequest serviceRequest = CreateRequest();
			serviceRequest.GetResponseStreamAsync((Stream respStream, Exception respError) =>
			{
				NiServiceHelpers.DeserializeXmlFromStream<StatusXml>(respStream, out var error);
				onComplete(new ServiceCompletedArgs<bool>(respError == null && error == null, respError ?? error, cancelled: false, null));
			});
		}
	}

	protected abstract class BaseReadProjectItemCall : ProjectServiceCall<Stream>
	{
		protected string ProjectId { get; set; }

		protected string ItemId { get; set; }

		protected BaseReadProjectItemCall(string projectId, string itemId, ServiceState serviceState, IEndpointService endpointService, IAuthService authService)
			: base(serviceState, endpointService, authService)
		{
			ProjectId = projectId;
			ItemId = itemId;
		}

		protected override void DoService(ServiceCompletedAction<Stream> onComplete)
		{
			IServiceRequest serviceRequest = CreateRequest();
			serviceRequest.GetResponseStreamAsync((Stream stream, Exception error) =>
			{
				onComplete(new ServiceCompletedArgs<Stream>(stream, error, cancelled: false, null));
			});
		}
	}

	protected abstract class BaseDeleteProjectItemCall : ProjectServiceCall<bool>
	{
		protected string ProjectId { get; set; }

		protected string ItemId { get; set; }

		protected BaseDeleteProjectItemCall(string projectId, string itemId, ServiceState serviceState, IEndpointService endpointService, IAuthService authService)
			: base(serviceState, endpointService, authService)
		{
			ProjectId = projectId;
			ItemId = itemId;
		}

		protected override void DoService(ServiceCompletedAction<bool> onComplete)
		{
			IServiceRequest serviceRequest = CreateRequest();
			serviceRequest.GetResponseStreamAsync((Stream stream, Exception error) =>
			{
				NiServiceHelpers.DeserializeXmlFromStream<StatusXml>(stream, out var error2);
				onComplete(new ServiceCompletedArgs<bool>(error == null && error2 == null, error ?? error2, cancelled: false, null));
			});
		}
	}

	protected abstract BaseGetProjectsForCurrentUserCall GetProjectsForCurrentUserCall();

	public void GetProjectsForCurrentUserAsync(ServiceCompletedAction<ProjectsXml> completed)
	{
		GetProjectsForCurrentUserCall().CallService(completed);
	}

	protected abstract BaseCreateProjectCall CreateProjectCall(ProjectMetadataXml metadata);

	public void CreateProjectAsync(ProjectMetadataXml metadata, ServiceCompletedAction<StatusXml> completed)
	{
		CreateProjectCall(metadata).CallService(completed);
	}

	protected abstract BaseReadProjectCall ReadProjectCall(string projectId);

	public void ReadProjectAsync(string projectId, ServiceCompletedAction<ProjectMetadataXml> completed)
	{
		ReadProjectCall(projectId).CallService(completed);
	}

	protected abstract BaseUpdateProjectCall UpdateProjectCall(string projectId, ProjectMetadataXml metadata);

	public void UpdateProjectAsync(string projectId, ProjectMetadataXml metadata, ServiceCompletedAction<bool> completed)
	{
		UpdateProjectCall(projectId, metadata).CallService(completed);
	}

	protected abstract BaseDeleteProjectCall DeleteProjectCall(string projectId);

	public void DeleteProjectAsync(string projectId, ServiceCompletedAction<bool> completed)
	{
		DeleteProjectCall(projectId).CallService(completed);
	}

	protected abstract BaseGetProjectItemsCall GetProjectItemsCall(string projectId);

	public void GetProjectItemsAsync(string projectId, ServiceCompletedAction<ProjectItemMetadataXml[]> completed)
	{
		GetProjectItemsCall(projectId).CallService(completed);
	}

	protected abstract BasePutProjectItemCall PutProjectItemCall(string projectId, string itemId, byte[] itemData);

	public void PutProjectItemAsync(string projectId, string itemId, byte[] itemData, ServiceCompletedAction<bool> completed)
	{
		PutProjectItemCall(projectId, itemId, itemData).CallService(completed);
	}

	protected abstract BaseRenameProjectItemCall RenameProjectItemCall(string projectId, string srcItemId, string destItemId);

	public void RenameProjectItemAsync(string projectId, string srcItemId, string destItemId, ServiceCompletedAction<bool> completed)
	{
		RenameProjectItemCall(projectId, srcItemId, destItemId).CallService(completed);
	}

	protected abstract BaseReadProjectItemCall ReadProjectItemCall(string projectId, string itemId);

	public void ReadProjectItemAsync(string projectId, string itemId, ServiceCompletedAction<Stream> completed)
	{
		ReadProjectItemCall(projectId, itemId).CallService(completed);
	}

	protected abstract BaseDeleteProjectItemCall DeleteProjectItemCall(string projectId, string itemId);

	public void DeleteProjectItemAsync(string projectId, string itemId, ServiceCompletedAction<bool> completed)
	{
		DeleteProjectItemCall(projectId, itemId).CallService(completed);
	}
}
