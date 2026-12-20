using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Silverlight.Testing.Service;

namespace Microsoft.Silverlight.Testing.Harness;

public class TestServiceProvider : ProviderBase
{
	private Dictionary<object, ProviderBase> _services;

	public string UniqueTestRunIdentifier { get; set; }

	internal int BusyServiceReferenceCounter { get; set; }

	public TestServiceProvider()
		: base(null, "All Test Services")
	{
		_services = new Dictionary<object, ProviderBase>();
	}

	public override void Initialize()
	{
		InitializeAllServices();
	}

	public void InitializeAllServices()
	{
		if (Enumerable.Count(_services.Values, (ProviderBase i) => !i.Initialized) > 0)
		{
			ProviderBase providerBase = _services.Values.First((ProviderBase i) => !i.Initialized);
			providerBase.InitializeCompleted += (object sender, EventArgs e) =>
			{
				InitializeAllServices();
			};
			providerBase.Initialize();
		}
		else
		{
			base.Initialize();
		}
	}

	public void RegisterService(TestServiceFeature feature, ProviderBase serviceInstance)
	{
		_services.Add(feature, serviceInstance);
	}

	public void RegisterService(string featureName, ProviderBase serviceInstance)
	{
		_services.Add(featureName, serviceInstance);
	}

	public void UnregisterService(TestServiceFeature feature)
	{
		_services.Remove(feature);
	}

	public void UnregisterService(string featureName)
	{
		_services.Remove(featureName);
	}

	public bool HasService(TestServiceFeature feature)
	{
		return GetServiceInternal(feature) != null;
	}

	public bool HasService(string featureName)
	{
		return GetServiceInternal(featureName) != null;
	}

	public TService GetService<TService>(TestServiceFeature feature) where TService : ProviderBase
	{
		RequireService(feature);
		return GetService(feature) as TService;
	}

	public ProviderBase GetService(TestServiceFeature feature)
	{
		return GetServiceInternal(feature);
	}

	public ProviderBase GetService(string featureName)
	{
		return GetServiceInternal(featureName);
	}

	public ProviderBase RequireService(TestServiceProvider feature, Type requiredType)
	{
		return RequireServiceInternal(feature, requiredType);
	}

	public ProviderBase RequireService(string featureName, Type requiredType)
	{
		return RequireServiceInternal(featureName, requiredType);
	}

	public ProviderBase RequireService(TestServiceFeature feature)
	{
		return RequireServiceInternal(feature);
	}

	public ProviderBase RequireService(string featureName)
	{
		return RequireServiceInternal(featureName);
	}

	private ProviderBase RequireServiceInternal(object feature)
	{
		ProviderBase serviceInternal = GetServiceInternal(feature);
		if (serviceInternal == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The test service feature \"{0}\" is not available, and is required for an operation.", new object[1] { feature.ToString() }));
		}
		return serviceInternal;
	}

	private ProviderBase RequireServiceInternal(object feature, Type cast)
	{
		ProviderBase providerBase = RequireServiceInternal(feature);
		Type type = providerBase.GetType();
		if (!cast.IsAssignableFrom(type))
		{
			throw new InvalidOperationException("A required test service feature was present, but not of the proper type for this application.");
		}
		return providerBase;
	}

	private ProviderBase GetServiceInternal(object feature)
	{
		if (_services.ContainsKey(feature))
		{
			return _services[feature];
		}
		return null;
	}
}
