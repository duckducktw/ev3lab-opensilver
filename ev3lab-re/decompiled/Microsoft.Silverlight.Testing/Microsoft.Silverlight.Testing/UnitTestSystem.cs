using System;
using System.Reflection;
using System.Windows;
using Microsoft.Silverlight.Testing.Client;
using Microsoft.Silverlight.Testing.Harness;
using Microsoft.Silverlight.Testing.Properties;
using Microsoft.Silverlight.Testing.Service;
using Microsoft.Silverlight.Testing.UnitTesting.Metadata;

namespace Microsoft.Silverlight.Testing;

public class UnitTestSystem
{
	private const string UnitTestSystemName = "Silverlight Unit Test Framework";

	private UnitTestHarness _harness;

	public static string SystemName => "Silverlight Unit Test Framework";

	public static string FrameworkFileVersion
	{
		get
		{
			string result = "Unknown";
			Assembly assembly = typeof(UnitTestSystem).Assembly;
			if (assembly.TryGetAssemblyAttribute<AssemblyFileVersionAttribute>(out var attribute))
			{
				result = attribute.Version;
			}
			return result;
		}
	}

	public event EventHandler<TestHarnessCompletedEventArgs> TestHarnessCompleted;

	public static void RegisterUnitTestProvider(IUnitTestProvider provider)
	{
		if (!UnitTestProviders.Providers.Contains(provider))
		{
			UnitTestProviders.Providers.Add(provider);
		}
	}

	public void Run(UnitTestSettings settings)
	{
		if (_harness == null)
		{
			_harness = settings.TestHarness;
			if (_harness == null)
			{
				throw new InvalidOperationException(UnitTestMessage.UnitTestSystem_Run_NoTestHarnessInSettings);
			}
			if (settings.TestService == null && !settings.TestServiceSetterCalled)
			{
				SetTestService(settings);
			}
			_harness.Settings = settings;
			_harness.TestHarnessCompleted += (object sender, TestHarnessCompletedEventArgs args) =>
			{
				OnTestHarnessCompleted(args);
			};
			if (settings.StartRunImmediately)
			{
				_harness.Run();
			}
		}
	}

	public static void SetStandardLogProviders(UnitTestSettings settings)
	{
		DebugOutputProvider debugOutputProvider = new DebugOutputProvider();
		debugOutputProvider.ShowAllFailures = true;
		settings.LogProviders.Add(debugOutputProvider);
		try
		{
			TryAddVisualStudioLogProvider(settings);
		}
		catch
		{
		}
		PrepareCustomLogProviders(settings);
	}

	private static void TryAddVisualStudioLogProvider(UnitTestSettings settings)
	{
		VisualStudioLogProvider item = new VisualStudioLogProvider();
		settings.LogProviders.Add(item);
	}

	public static UnitTestSettings CreateDefaultSettings()
	{
		return CreateDefaultSettings(Assembly.GetCallingAssembly());
	}

	private void OnTestHarnessCompleted(TestHarnessCompletedEventArgs args)
	{
		TestHarnessCompleted?.Invoke(this, args);
	}

	private static UnitTestSettings CreateDefaultSettings(Assembly callingAssembly)
	{
		UnitTestSettings unitTestSettings = new UnitTestSettings();
		if ((object)callingAssembly != null)
		{
			unitTestSettings.TestAssemblies.Add(callingAssembly);
		}
		SetStandardLogProviders(unitTestSettings);
		unitTestSettings.TestHarness = new UnitTestHarness();
		SetTestService(unitTestSettings);
		return unitTestSettings;
	}

	public static void PrepareCustomLogProviders(UnitTestSettings settings)
	{
	}

	public static void SetTestService(UnitTestSettings settings)
	{
		settings.TestService = new SilverlightTestService(settings);
	}

	public static UIElement CreateTestPage()
	{
		UnitTestSettings settings = CreateDefaultSettings(Assembly.GetCallingAssembly());
		return CreateTestPage(settings);
	}

	public static UIElement CreateTestPage(UnitTestSettings settings)
	{
		UnitTestSystem system = new UnitTestSystem();
		Type type = ((Environment.OSVersion.Platform == PlatformID.WinCE) ? typeof(MobileTestPage) : typeof(TestPage));
		Type typeFromHandle = typeof(ITestPage);
		if ((object)settings.TestPanelType != null && typeFromHandle.IsAssignableFrom(settings.TestPanelType))
		{
			type = settings.TestPanelType;
		}
		object obj;
		try
		{
			obj = Activator.CreateInstance(type, settings.TestHarness);
		}
		catch
		{
			obj = Activator.CreateInstance(type);
		}
		PrepareTestService(settings, () =>
		{
			system.Run(settings);
		});
		return (UIElement)((obj is UIElement) ? obj : null);
	}

	private static void MergeSettingsAndParameters(TestServiceProvider testService, UnitTestSettings inputSettings)
	{
		if (testService == null || !testService.HasService(TestServiceFeature.RunSettings))
		{
			return;
		}
		SettingsProvider service = testService.GetService<SettingsProvider>(TestServiceFeature.RunSettings);
		foreach (string key in service.Settings.Keys)
		{
			inputSettings.Parameters.ContainsKey(key);
			inputSettings.Parameters[key] = service.Settings[key];
		}
	}

	private static void PrepareTestService(UnitTestSettings inputSettings, Action complete)
	{
		TestServiceProvider testService = inputSettings.TestService;
		if (testService != null && !testService.Initialized)
		{
			Action after = () =>
			{
				MergeSettingsAndParameters(testService, inputSettings);
				complete();
			};
			testService.InitializeCompleted += (object sender, EventArgs e) =>
			{
				after();
			};
			testService.Initialize();
		}
		else
		{
			complete();
		}
	}
}
