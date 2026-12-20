using NationalInstruments.Web.NiDotComServices.Base;

namespace NationalInstruments.Web.NiDotComServices.Features;

public interface IFeaturesService
{
	void GetFeatures(FeaturesXml features, ServiceCompletedAction<FeaturesXml> onComplete);
}
