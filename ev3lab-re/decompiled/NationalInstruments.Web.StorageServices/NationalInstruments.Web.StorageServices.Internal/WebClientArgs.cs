using System;
using NationalInstruments.Web.NiDotComServices;
using NationalInstruments.Web.NiDotComServices.Auth;
using NationalInstruments.Web.NiDotComServices.Endpoints;

namespace NationalInstruments.Web.StorageServices.Internal;

internal class WebClientArgs : ClientArgs
{
	public ServiceState ServiceState { get; private set; }

	public IEndpointService EndpointService { get; private set; }

	public IAuthService AuthService { get; private set; }

	public IProjectService ProjectService { get; private set; }

	public WebClientArgs(ServiceState serviceState)
		: this(serviceState, null, null, null)
	{
	}

	internal WebClientArgs(ServiceState serviceState, IEndpointService endpointService, IAuthService authService, IProjectService projectService)
		: base(StorageType.WebStorage)
	{
		if (serviceState == null)
		{
			throw new ArgumentNullException("serviceState");
		}
		ServiceState = serviceState;
		EndpointService = endpointService ?? new HttpEndpointService(serviceState);
		AuthService = authService ?? new HttpAuthService(serviceState, EndpointService);
		ProjectService = projectService ?? new HttpProjectService(serviceState, EndpointService, AuthService);
	}
}
