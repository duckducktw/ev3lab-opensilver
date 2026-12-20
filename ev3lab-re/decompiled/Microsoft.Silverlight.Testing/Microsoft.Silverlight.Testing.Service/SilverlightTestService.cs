using System;
using System.Windows;
using Microsoft.Silverlight.Testing.Harness;

namespace Microsoft.Silverlight.Testing.Service;

public class SilverlightTestService : TestServiceProvider
{
	private class ServiceVerifier
	{
		private const string VerificationServiceName = "ping";

		public string Hostname { get; set; }

		public int Port { get; set; }

		public string ServicePath { get; set; }

		public Uri ServiceUri
		{
			get
			{
				string text = "http://";
				if (Application.Current != null && Application.Current.Host != null && Application.Current.Host.Source != null && Application.Current.Host.Source.Scheme == "https")
				{
					text = "https://";
				}
				return new Uri(text + Hostname + ":" + Port + ServicePath);
			}
		}

		public void Verify(Action success, Action failure)
		{
			WebTestService webTestService = new WebTestService(ServiceUri);
			webTestService.CallMethod("ping", (ServiceResult result) =>
			{
				Action action = ((result != null && result.Successful) ? success : failure);
				action();
			});
		}
	}

	private ServiceVerifier _webService;

	public ServiceType ServiceType { get; private set; }

	public WebTestService WebService { get; private set; }

	public SilverlightTestService()
	{
		if (Application.Current.Host != null && Application.Current.Host.Source != null)
		{
			Uri source = Application.Current.Host.Source;
			switch (source.Scheme)
			{
			case "file":
				ServiceType = ServiceType.Direct;
				break;
			case "http":
				ServiceType = ServiceType.WebService;
				SetServicePath(null);
				SetCustomIdentification();
				break;
			default:
				ServiceType = ServiceType.None;
				break;
			}
		}
	}

	public SilverlightTestService(UnitTestSettings settings)
		: this()
	{
		if (ServiceType == ServiceType.WebService)
		{
			SetServicePath(settings);
		}
	}

	public override void Initialize()
	{
		if (ServiceType.WebService == ServiceType)
		{
			AttemptServiceConnection();
		}
		else
		{
			ContinueInitialization();
		}
	}

	public void SetCustomIdentification()
	{
		string text = "test_run";
		char[] anyOf = new char[2] { '&', '?' };
		UniqueTestRunIdentifier = Guid.NewGuid().ToString();
		if (Application.Current == null || Application.Current.Host == null || !(Application.Current.Host.Source != null))
		{
			return;
		}
		Uri source = Application.Current.Host.Source;
		if (source.Query.Contains(text))
		{
			string text2 = source.Query.Substring(source.Query.IndexOf(text, StringComparison.OrdinalIgnoreCase) + text.Length + 1);
			int num = text2.IndexOfAny(anyOf);
			if (num >= 0)
			{
				text2 = text2.Substring(0, num);
			}
			UniqueTestRunIdentifier = text2;
		}
	}

	private void SetServicePath(UnitTestSettings settings)
	{
		bool flag = settings != null && !string.IsNullOrEmpty(settings.TestServiceHostname) && !string.IsNullOrEmpty(settings.TestServicePath);
		_webService = new ServiceVerifier
		{
			Hostname = (flag ? settings.TestServiceHostname : "localhost"),
			Port = (flag ? settings.TestServicePort : 8000),
			ServicePath = (flag ? settings.TestServicePath : "/externalInterface/")
		};
	}

	private void AttemptServiceConnection()
	{
		_webService.Verify(() =>
		{
			WebService = new WebTestService(_webService.ServiceUri);
			ContinueInitialization();
		}, () =>
		{
			ServiceType = ServiceType.Direct;
			_webService = null;
			ContinueInitialization();
		});
	}

	private void ContinueInitialization()
	{
		PopulateProviders();
		base.Initialize();
	}

	private void PopulateProviders()
	{
		if (ServiceType.Direct == ServiceType)
		{
			IsolatedStorageSettingsProvider serviceInstance = new IsolatedStorageSettingsProvider(this);
			RegisterService(TestServiceFeature.RunSettings, serviceInstance);
		}
		if (ServiceType.WebService == ServiceType)
		{
			SettingsProvider serviceInstance2 = new WebSettingsProvider(this);
			RegisterService(TestServiceFeature.RunSettings, serviceInstance2);
			CodeCoverageProvider serviceInstance3 = new WebCodeCoverageProvider(this);
			RegisterService(TestServiceFeature.CodeCoverageReporting, serviceInstance3);
			TestReportingProvider serviceInstance4 = new WebTestReportingProvider(this);
			RegisterService(TestServiceFeature.TestReporting, serviceInstance4);
			EnvironmentProvider serviceInstance5 = new WebEnvironmentProvider(this);
			RegisterService(TestServiceFeature.EnvironmentServices, serviceInstance5);
		}
	}
}
