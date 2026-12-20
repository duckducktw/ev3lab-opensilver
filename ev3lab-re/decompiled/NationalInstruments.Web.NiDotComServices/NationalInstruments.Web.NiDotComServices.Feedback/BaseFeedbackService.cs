using System;
using System.IO;
using NationalInstruments.Web.NiDotComServices.Auth;
using NationalInstruments.Web.NiDotComServices.Base;
using NationalInstruments.Web.NiDotComServices.Endpoints;

namespace NationalInstruments.Web.NiDotComServices.Feedback;

public abstract class BaseFeedbackService : IFeedbackService
{
	protected abstract class FeedbackServiceCall<T> : NiServiceCall<T>
	{
		protected FeedbackServiceCall(ServiceState serviceState, IEndpointService endpointService, IAuthService authService)
			: base(serviceState)
		{
			PreValidateHandlers.Add(new EndpointPreValidate("feedback", endpointService, serviceState));
			PreValidateHandlers.Add(new AuthPreValidate(authService, serviceState));
			ServiceRetryHandlers.Add(new AuthServiceRetry<T>(authService, serviceState));
		}
	}

	protected abstract class BaseSubmitFeedbackCall : FeedbackServiceCall<bool>
	{
		protected FeedbackXml Feedback { get; set; }

		protected BaseSubmitFeedbackCall(FeedbackXml feedback, ServiceState serviceState, IEndpointService endpointService, IAuthService authService)
			: base(serviceState, endpointService, authService)
		{
			Feedback = feedback;
		}

		protected override void DoService(ServiceCompletedAction<bool> onComplete)
		{
			IServiceRequest svcCall = CreateRequest();
			svcCall.GetRequestStreamAsync((Stream reqStream, Exception reqError) =>
			{
				NiServiceHelpers.SerializeXmlToStream(reqStream, Feedback, out var error);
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

	protected abstract BaseSubmitFeedbackCall SubmitFeedbackCall(FeedbackXml feedback);

	public void SubmitFeedback(FeedbackXml feedback, ServiceCompletedAction<bool> onComplete)
	{
		SubmitFeedbackCall(feedback).CallService(onComplete);
	}
}
