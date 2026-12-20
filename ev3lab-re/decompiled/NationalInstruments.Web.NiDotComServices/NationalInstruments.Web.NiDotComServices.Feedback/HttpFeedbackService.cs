using System;
using NationalInstruments.Web.NiDotComServices.Auth;
using NationalInstruments.Web.NiDotComServices.Base;
using NationalInstruments.Web.NiDotComServices.Endpoints;

namespace NationalInstruments.Web.NiDotComServices.Feedback;

public class HttpFeedbackService : BaseFeedbackService
{
	private class HttpSubmitFeedbackCall : BaseSubmitFeedbackCall
	{
		public HttpSubmitFeedbackCall(FeedbackXml feedback, ServiceState serviceState, IEndpointService endpointService, IAuthService authService)
			: base(feedback, serviceState, endpointService, authService)
		{
		}

		public override IServiceRequest CreateRequest()
		{
			Uri uri = ServiceState.ServiceEndpoints["feedback"];
			return new HttpServiceRequest(uri, ServiceState, "POST", useMethodOverride: false);
		}
	}

	private ServiceState _serviceState;

	private IEndpointService _endpointService;

	private IAuthService _authService;

	public HttpFeedbackService(ServiceState serviceState, IEndpointService endpointService, IAuthService authService)
	{
		_serviceState = serviceState;
		_endpointService = endpointService;
		_authService = authService;
	}

	protected override BaseSubmitFeedbackCall SubmitFeedbackCall(FeedbackXml feedback)
	{
		return new HttpSubmitFeedbackCall(feedback, _serviceState, _endpointService, _authService);
	}
}
