using System;
using System.IO;
using NationalInstruments.Web.NiDotComServices.Auth;
using NationalInstruments.Web.NiDotComServices.Base;
using NationalInstruments.Web.NiDotComServices.Endpoints;

namespace NationalInstruments.Web.NiDotComServices.Features;

public abstract class BaseFeaturesService : IFeaturesService
{
	protected abstract class FeaturesServiceCall<T> : NiServiceCall<T>
	{
		protected FeaturesServiceCall(ServiceState serviceState, IEndpointService endpointService, IAuthService authService)
			: base(serviceState)
		{
			PreValidateHandlers.Add(new EndpointPreValidate("features", endpointService, serviceState));
			PreValidateHandlers.Add(new AuthPreValidate(authService, serviceState));
			ServiceRetryHandlers.Add(new AuthServiceRetry<T>(authService, serviceState));
		}
	}

	protected abstract class BaseGetFeaturesCall : FeaturesServiceCall<FeaturesXml>
	{
		protected FeaturesXml Features { get; set; }

		protected BaseGetFeaturesCall(FeaturesXml features, ServiceState serviceState, IEndpointService endpointService, IAuthService authService)
			: base(serviceState, endpointService, authService)
		{
			Features = features;
		}

		protected override void DoService(ServiceCompletedAction<FeaturesXml> onComplete)
		{
			IServiceRequest svcCall = CreateRequest();
			svcCall.GetRequestStreamAsync((Stream reqStream, Exception reqError) =>
			{
				NiServiceHelpers.SerializeXmlToStream(reqStream, Features, out var error);
				if (reqError == null && error == null)
				{
					svcCall.GetResponseStreamAsync((Stream respStream, Exception respError) =>
					{
						FeaturesXml result = NiServiceHelpers.DeserializeXmlFromStream<FeaturesXml>(respStream, out var error2);
						onComplete(new ServiceCompletedArgs<FeaturesXml>(result, respError ?? error2, cancelled: false, null));
					});
				}
				else
				{
					onComplete(new ServiceCompletedArgs<FeaturesXml>(null, reqError ?? error, cancelled: false, null));
				}
			});
		}
	}

	protected abstract BaseGetFeaturesCall GetFeaturesCall(FeaturesXml features);

	public void GetFeatures(FeaturesXml features, ServiceCompletedAction<FeaturesXml> onComplete)
	{
		GetFeaturesCall(features).CallService(onComplete);
	}
}
