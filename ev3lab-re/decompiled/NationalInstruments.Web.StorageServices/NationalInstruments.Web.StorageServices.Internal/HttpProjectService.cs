using System;
using NationalInstruments.Web.NiDotComServices;
using NationalInstruments.Web.NiDotComServices.Auth;
using NationalInstruments.Web.NiDotComServices.Base;
using NationalInstruments.Web.NiDotComServices.Endpoints;
using NationalInstruments.Web.StorageServices.Restricted;

namespace NationalInstruments.Web.StorageServices.Internal;

internal class HttpProjectService : BaseProjectService
{
	private class HttpGetProjectsForCurrentUserCall : BaseGetProjectsForCurrentUserCall
	{
		public HttpGetProjectsForCurrentUserCall(ServiceState serviceState, IEndpointService endpointService, IAuthService authService)
			: base(serviceState, endpointService, authService)
		{
		}

		public override IServiceRequest CreateRequest()
		{
			Uri uri = new Uri(ServiceState.ServiceEndpoints["projects"], "projects/");
			return new HttpServiceRequest(uri, ServiceState, "GET", useMethodOverride: true);
		}
	}

	private class HttpCreateProjectCall : BaseCreateProjectCall
	{
		public HttpCreateProjectCall(ProjectMetadataXml metadata, ServiceState serviceState, IEndpointService endpointService, IAuthService authService)
			: base(metadata, serviceState, endpointService, authService)
		{
		}

		public override IServiceRequest CreateRequest()
		{
			Uri uri = new Uri(ServiceState.ServiceEndpoints["projects"], "projects/");
			HttpServiceRequest httpServiceRequest = new HttpServiceRequest(uri, ServiceState, "POST", useMethodOverride: false);
			httpServiceRequest.ContentType = "application/xml";
			return httpServiceRequest;
		}
	}

	private class HttpReadProjectCall : BaseReadProjectCall
	{
		public HttpReadProjectCall(string projectId, ServiceState serviceState, IEndpointService endpointService, IAuthService authService)
			: base(projectId, serviceState, endpointService, authService)
		{
		}

		public override IServiceRequest CreateRequest()
		{
			Uri uri = new Uri(ServiceState.ServiceEndpoints["projects"], "projects/" + ProjectId);
			return new HttpServiceRequest(uri, ServiceState, "GET", useMethodOverride: true);
		}
	}

	private class HttpUpdateProjectCall : BaseUpdateProjectCall
	{
		public HttpUpdateProjectCall(string projectId, ProjectMetadataXml metadata, ServiceState serviceState, IEndpointService endpointService, IAuthService authService)
			: base(projectId, metadata, serviceState, endpointService, authService)
		{
		}

		public override IServiceRequest CreateRequest()
		{
			Uri uri = new Uri(ServiceState.ServiceEndpoints["projects"], "projects/" + ProjectId);
			HttpServiceRequest httpServiceRequest = new HttpServiceRequest(uri, ServiceState, "PUT", useMethodOverride: true);
			httpServiceRequest.ContentType = "application/xml";
			return httpServiceRequest;
		}
	}

	private class HttpDeleteProjectCall : BaseDeleteProjectCall
	{
		public HttpDeleteProjectCall(string projectId, ServiceState serviceState, IEndpointService endpointService, IAuthService authService)
			: base(projectId, serviceState, endpointService, authService)
		{
		}

		public override IServiceRequest CreateRequest()
		{
			Uri uri = new Uri(ServiceState.ServiceEndpoints["projects"], "projects/" + ProjectId);
			return new HttpServiceRequest(uri, ServiceState, "DELETE", useMethodOverride: true);
		}
	}

	private class HttpGetProjectItemsCall : BaseGetProjectItemsCall
	{
		public HttpGetProjectItemsCall(string projectId, ServiceState serviceState, IEndpointService endpointService, IAuthService authService)
			: base(projectId, serviceState, endpointService, authService)
		{
		}

		public override IServiceRequest CreateRequest()
		{
			Uri uri = new Uri(ServiceState.ServiceEndpoints["projects"], "projects/" + ProjectId + "/items/");
			return new HttpServiceRequest(uri, ServiceState, "GET", useMethodOverride: true);
		}
	}

	private class HttpPutProjectItemCall : BasePutProjectItemCall
	{
		public HttpPutProjectItemCall(string projectId, string itemId, byte[] itemData, ServiceState serviceState, IEndpointService endpointService, IAuthService authService)
			: base(projectId, itemId, itemData, serviceState, endpointService, authService)
		{
		}

		public override IServiceRequest CreateRequest()
		{
			Uri uri = new Uri(ServiceState.ServiceEndpoints["projects"], "projects/" + ProjectId + "/items/" + Uri.EscapeUriString(ItemId));
			HttpServiceRequest httpServiceRequest = new HttpServiceRequest(uri, ServiceState, "PUT", useMethodOverride: true);
			httpServiceRequest.ContentType = "application/octet-stream";
			return httpServiceRequest;
		}
	}

	private class RenameHttpServiceRequest : HttpServiceRequest
	{
		public RenameHttpServiceRequest(string srcItemId, Uri uri, ServiceState serviceState)
			: base(uri, serviceState, "PUT", useMethodOverride: true)
		{
			Request.Headers["x-ni-rename-source"] = srcItemId;
		}
	}

	private class HttpRenameProjectItemCall : BaseRenameProjectItemCall
	{
		public HttpRenameProjectItemCall(string projectId, string srcItemId, string destItemId, ServiceState serviceState, IEndpointService endpointService, IAuthService authService)
			: base(projectId, srcItemId, destItemId, serviceState, endpointService, authService)
		{
		}

		public override IServiceRequest CreateRequest()
		{
			Uri uri = new Uri(ServiceState.ServiceEndpoints["projects"], "projects/" + ProjectId + "/items/" + Uri.EscapeUriString(DestItemId));
			HttpServiceRequest httpServiceRequest = new RenameHttpServiceRequest(SrcItemId, uri, ServiceState);
			httpServiceRequest.ContentType = "application/octet-stream";
			return httpServiceRequest;
		}
	}

	private class HttpReadProjectItemRequest : HttpServiceRequest
	{
		public HttpReadProjectItemRequest(Uri uri, ServiceState serviceState, string method, bool useMethodOverride)
			: base(uri, serviceState, method, useMethodOverride)
		{
		}

		public override Exception GetExceptionForStatusXml(StatusXml status)
		{
			if (status.StatusCode == 404)
			{
				return new ServiceException(status.ToString(), ErrorCode.FileNotFound);
			}
			return base.GetExceptionForStatusXml(status);
		}
	}

	private class HttpReadProjectItemCall : BaseReadProjectItemCall
	{
		public HttpReadProjectItemCall(string projectId, string itemId, ServiceState serviceState, IEndpointService endpointService, IAuthService authService)
			: base(projectId, itemId, serviceState, endpointService, authService)
		{
		}

		public override IServiceRequest CreateRequest()
		{
			Uri uri = new Uri(ServiceState.ServiceEndpoints["projects"], "projects/" + ProjectId + "/items/" + Uri.EscapeUriString(ItemId));
			return new HttpReadProjectItemRequest(uri, ServiceState, "GET", useMethodOverride: true);
		}
	}

	private class HttpDeleteProjectItemCall : BaseDeleteProjectItemCall
	{
		public HttpDeleteProjectItemCall(string projectId, string itemId, ServiceState serviceState, IEndpointService endpointService, IAuthService authService)
			: base(projectId, itemId, serviceState, endpointService, authService)
		{
		}

		public override IServiceRequest CreateRequest()
		{
			Uri uri = new Uri(ServiceState.ServiceEndpoints["projects"], "projects/" + ProjectId + "/items/" + Uri.EscapeUriString(ItemId));
			return new HttpServiceRequest(uri, ServiceState, "DELETE", useMethodOverride: true);
		}
	}

	private const string EndpointName = "projects";

	private ServiceState _serviceState;

	private IEndpointService _endpointService;

	private IAuthService _authService;

	public HttpProjectService(ServiceState serviceState, IEndpointService endpointService, IAuthService authService)
	{
		_serviceState = serviceState;
		_endpointService = endpointService;
		_authService = authService;
	}

	protected override BaseGetProjectsForCurrentUserCall GetProjectsForCurrentUserCall()
	{
		return new HttpGetProjectsForCurrentUserCall(_serviceState, _endpointService, _authService);
	}

	protected override BaseCreateProjectCall CreateProjectCall(ProjectMetadataXml metadata)
	{
		return new HttpCreateProjectCall(metadata, _serviceState, _endpointService, _authService);
	}

	protected override BaseReadProjectCall ReadProjectCall(string projectId)
	{
		return new HttpReadProjectCall(projectId, _serviceState, _endpointService, _authService);
	}

	protected override BaseUpdateProjectCall UpdateProjectCall(string projectId, ProjectMetadataXml metadata)
	{
		return new HttpUpdateProjectCall(projectId, metadata, _serviceState, _endpointService, _authService);
	}

	protected override BaseDeleteProjectCall DeleteProjectCall(string projectId)
	{
		return new HttpDeleteProjectCall(projectId, _serviceState, _endpointService, _authService);
	}

	protected override BaseGetProjectItemsCall GetProjectItemsCall(string projectId)
	{
		return new HttpGetProjectItemsCall(projectId, _serviceState, _endpointService, _authService);
	}

	protected override BasePutProjectItemCall PutProjectItemCall(string projectId, string itemId, byte[] itemData)
	{
		return new HttpPutProjectItemCall(projectId, itemId, itemData, _serviceState, _endpointService, _authService);
	}

	protected override BaseRenameProjectItemCall RenameProjectItemCall(string projectId, string srcItemId, string destItemId)
	{
		return new HttpRenameProjectItemCall(projectId, srcItemId, destItemId, _serviceState, _endpointService, _authService);
	}

	protected override BaseReadProjectItemCall ReadProjectItemCall(string projectId, string itemId)
	{
		return new HttpReadProjectItemCall(projectId, itemId, _serviceState, _endpointService, _authService);
	}

	protected override BaseDeleteProjectItemCall DeleteProjectItemCall(string projectId, string itemId)
	{
		return new HttpDeleteProjectItemCall(projectId, itemId, _serviceState, _endpointService, _authService);
	}
}
