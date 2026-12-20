using NationalInstruments.Web.NiDotComServices.Base;

namespace NationalInstruments.Web.NiDotComServices.Links;

public interface ILinkService
{
	void GetLinks(string feedName, ServiceCompletedAction<FeedXml> onComplete);
}
