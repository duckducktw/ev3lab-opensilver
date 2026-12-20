using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Threading;
using NationalInstruments.Web.NiDotComServices.Auth;
using NationalInstruments.Web.NiDotComServices.Base;
using NationalInstruments.Web.NiDotComServices.Endpoints;

namespace NationalInstruments.Web.NiDotComServices.Features;

public class FeaturesServiceClient
{
	private IFeaturesService _featuresService;

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private ServiceState _serviceState;

	public FeaturesServiceClient(ServiceState serviceState)
		: this(serviceState, null, null, null)
	{
	}

	public FeaturesServiceClient(ServiceState serviceState, IFeaturesService featuresService, IAuthService authService, IEndpointService endpointService)
	{
		endpointService = endpointService ?? new HttpEndpointService(serviceState);
		authService = authService ?? new HttpAuthService(serviceState, endpointService);
		_featuresService = featuresService ?? new HttpFeaturesService(serviceState, endpointService, authService);
		_serviceState = serviceState;
	}

	public void GetLicensedFeaturesAsync(string[] featureNames, Dispatcher dispatcher, ServiceComplete<LicensedWebFeatureSet> onComplete)
	{
		if (featureNames == null)
		{
			throw new ArgumentNullException("featureNames");
		}
		FeaturesXml featuresXml = new FeaturesXml();
		FeatureXml[] array = new FeatureXml[featureNames.Length];
		for (int i = 0; i < featureNames.Length; i++)
		{
			array[i] = new FeatureXml();
			array[i].Name = featureNames[i];
		}
		featuresXml.Features = array;
		_featuresService.GetFeatures(featuresXml, (ServiceCompletedArgs<FeaturesXml> args) =>
		{
			LicensedWebFeatureSet licensedWebFeatureSet = null;
			if (args.Error == null)
			{
				List<LicensedWebFeature> list = new List<LicensedWebFeature>();
				if (args.Result.Features != null)
				{
					FeatureXml[] features = args.Result.Features;
					foreach (FeatureXml featureXml in features)
					{
						Dictionary<string, string> dictionary = new Dictionary<string, string>();
						if (featureXml.Attributes != null)
						{
							FeatureAttributeXml[] attributes = featureXml.Attributes;
							foreach (FeatureAttributeXml featureAttributeXml in attributes)
							{
								dictionary[featureAttributeXml.Name] = featureAttributeXml.Value;
							}
						}
						LicensedWebFeature item = new LicensedWebFeature(featureXml.Name, dictionary);
						list.Add(item);
					}
				}
				licensedWebFeatureSet = new LicensedWebFeatureSet(list);
			}
			if (onComplete != null)
			{
				if (dispatcher != null)
				{
					dispatcher.BeginInvoke((Delegate)onComplete, new object[2] { licensedWebFeatureSet, args.Error });
				}
				else
				{
					onComplete(licensedWebFeatureSet, args.Error);
				}
			}
		});
	}
}
