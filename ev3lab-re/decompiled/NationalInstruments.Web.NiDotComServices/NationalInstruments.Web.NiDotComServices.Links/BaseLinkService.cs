using System;
using System.IO;
using NationalInstruments.Web.NiDotComServices.Base;
using NationalInstruments.Web.NiDotComServices.Endpoints;

namespace NationalInstruments.Web.NiDotComServices.Links;

public abstract class BaseLinkService : ILinkService
{
	protected abstract class LinkServiceCall<T> : NiServiceCall<T>
	{
		protected LinkServiceCall(ServiceState serviceState, IEndpointService endpointService)
			: base(serviceState)
		{
			PreValidateHandlers.Add(new EndpointPreValidate("links", endpointService, serviceState));
		}
	}

	protected abstract class BaseGetLinksCall : LinkServiceCall<FeedXml>
	{
		protected string FeedName { get; set; }

		protected BaseGetLinksCall(string feedName, ServiceState serviceState, IEndpointService endpointService)
			: base(serviceState, endpointService)
		{
			FeedName = feedName;
		}

		protected override void DoService(ServiceCompletedAction<FeedXml> onComplete)
		{
			IServiceRequest serviceRequest = CreateRequest();
			serviceRequest.GetResponseStreamAsync((Stream stream, Exception error) =>
			{
				FeedXml result = NiServiceHelpers.DeserializeXmlFromStream<FeedXml>(stream, out var error2);
				onComplete(new ServiceCompletedArgs<FeedXml>(result, error ?? error2, cancelled: false, null));
			});
		}
	}

	private IEndpointService _endpointService;

	private ServiceState _serviceState;

	protected IEndpointService EndpointService => _endpointService;

	protected ServiceState ServiceState => _serviceState;

	protected BaseLinkService(ServiceState serviceState, IEndpointService endpointService)
	{
		_serviceState = serviceState;
		_endpointService = endpointService;
	}

	protected abstract BaseGetLinksCall GetLinksCall(string feedName);

	public void GetLinks(string feedName, ServiceCompletedAction<FeedXml> onComplete)
	{
		GetLinksCall(feedName).CallService(onComplete);
	}
}
