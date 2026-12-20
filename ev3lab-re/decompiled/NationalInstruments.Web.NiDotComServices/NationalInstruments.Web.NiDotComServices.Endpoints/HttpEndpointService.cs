using NationalInstruments.Web.NiDotComServices.Base;

namespace NationalInstruments.Web.NiDotComServices.Endpoints;

public class HttpEndpointService : BaseEndpointService
{
	private class HttpGetEndpointsCall : BaseGetEndpointsCall
	{
		public HttpGetEndpointsCall(ServiceState serviceState)
			: base(serviceState)
		{
		}

		public override IServiceRequest CreateRequest()
		{
			return new HttpServiceRequest(ServiceState.EndpointUrl, ServiceState, "GET", useMethodOverride: false);
		}
	}

	public HttpEndpointService(ServiceState serviceState)
		: base(serviceState)
	{
	}

	protected override BaseGetEndpointsCall GetEndpointsCall()
	{
		return new HttpGetEndpointsCall(ServiceState);
	}
}
