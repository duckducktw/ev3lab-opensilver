using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Threading;
using NationalInstruments.Web.NiDotComServices.Auth;
using NationalInstruments.Web.NiDotComServices.Base;
using NationalInstruments.Web.NiDotComServices.Endpoints;

namespace NationalInstruments.Web.NiDotComServices.Feedback;

public class FeedbackServiceClient
{
	private IFeedbackService _feedbackService;

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private ServiceState _serviceState;

	public FeedbackServiceClient(ServiceState serviceState)
		: this(serviceState, null, null, null)
	{
	}

	public FeedbackServiceClient(ServiceState serviceState, IFeedbackService feedbackService, IAuthService authService, IEndpointService endpointService)
	{
		endpointService = endpointService ?? new HttpEndpointService(serviceState);
		authService = authService ?? new HttpAuthService(serviceState, endpointService);
		_feedbackService = feedbackService ?? new HttpFeedbackService(serviceState, endpointService, authService);
		_serviceState = serviceState;
	}

	public void SubmitFeedbackAsync(string category, string feedback, Dispatcher dispatcher, ServiceComplete<bool> onComplete)
	{
		FeedbackXml feedbackXml = new FeedbackXml();
		feedbackXml.Category = category;
		feedbackXml.Text = feedback;
		FeedbackXml feedback2 = feedbackXml;
		_feedbackService.SubmitFeedback(feedback2, (ServiceCompletedArgs<bool> args) =>
		{
			bool flag = args.Error == null;
			if (onComplete != null)
			{
				if (dispatcher != null)
				{
					dispatcher.BeginInvoke((Delegate)onComplete, new object[2] { flag, args.Error });
				}
				else
				{
					onComplete(flag, args.Error);
				}
			}
		});
	}
}
