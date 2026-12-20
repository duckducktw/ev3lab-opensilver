using System;
using NationalInstruments.Web.NiDotComServices.Base;
using NationalInstruments.Web.NiDotComServices.Endpoints;

namespace NationalInstruments.Web.NiDotComServices.Links;

public class HttpLinkService : BaseLinkService
{
	protected class HttpGetLinksCall : BaseGetLinksCall
	{
		public HttpGetLinksCall(string feedName, ServiceState serviceState, IEndpointService endpointService)
			: base(feedName, serviceState, endpointService)
		{
		}

		public override IServiceRequest CreateRequest()
		{
			Uri uri = new Uri(ServiceState.ServiceEndpoints["links"], new Uri(FeedName, UriKind.Relative));
			return new HttpServiceRequest(uri, ServiceState, "GET", useMethodOverride: false);
		}
	}

	public HttpLinkService(ServiceState serviceState, IEndpointService endpointService)
		: base(serviceState, endpointService)
	{
	}

	protected override BaseGetLinksCall GetLinksCall(string feedName)
	{
		return new HttpGetLinksCall(feedName, ServiceState, EndpointService);
	}
}
