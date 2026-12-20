using System;
using NationalInstruments.Web.NiDotComServices.Auth;
using NationalInstruments.Web.NiDotComServices.Base;
using NationalInstruments.Web.NiDotComServices.Endpoints;

namespace NationalInstruments.Web.NiDotComServices.Features;

public class HttpFeaturesService : BaseFeaturesService
{
	private class HttpGetFeaturesCall : BaseGetFeaturesCall
	{
		public HttpGetFeaturesCall(FeaturesXml features, ServiceState serviceState, IEndpointService endpointService, IAuthService authService)
			: base(features, serviceState, endpointService, authService)
		{
		}

		public override IServiceRequest CreateRequest()
		{
			Uri uri = ServiceState.ServiceEndpoints["features"];
			return new HttpServiceRequest(uri, ServiceState, "POST", useMethodOverride: false);
		}
	}

	private ServiceState _serviceState;

	private IEndpointService _endpointService;

	private IAuthService _authService;

	public HttpFeaturesService(ServiceState serviceState, IEndpointService endpointService, IAuthService authService)
	{
		_serviceState = serviceState;
		_endpointService = endpointService;
		_authService = authService;
	}

	protected override BaseGetFeaturesCall GetFeaturesCall(FeaturesXml features)
	{
		return new HttpGetFeaturesCall(features, _serviceState, _endpointService, _authService);
	}
}
