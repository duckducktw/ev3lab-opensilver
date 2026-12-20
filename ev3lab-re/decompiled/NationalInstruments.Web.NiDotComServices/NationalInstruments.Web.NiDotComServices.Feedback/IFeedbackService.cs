using NationalInstruments.Web.NiDotComServices.Base;

namespace NationalInstruments.Web.NiDotComServices.Feedback;

public interface IFeedbackService
{
	void SubmitFeedback(FeedbackXml feedback, ServiceCompletedAction<bool> onComplete);
}
