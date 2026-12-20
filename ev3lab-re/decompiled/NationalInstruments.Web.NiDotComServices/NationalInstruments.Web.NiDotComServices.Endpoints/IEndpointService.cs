using NationalInstruments.Web.NiDotComServices.Base;

namespace NationalInstruments.Web.NiDotComServices.Endpoints;

public interface IEndpointService
{
	void GetEndpoints(ServiceCompletedAction<ServicesXml> onComplete);
}
