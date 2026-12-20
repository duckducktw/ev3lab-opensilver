using System;
using System.Collections.Generic;
using System.Reflection;
using System.Windows;
using System.Windows.Shapes;
using System.Windows.Threading;
using Microsoft.Silverlight.Testing.Properties;
using Microsoft.Silverlight.Testing.Service;
using Microsoft.Silverlight.Testing.UnitTesting.Metadata;

namespace Microsoft.Silverlight.Testing.Harness;

public class UnitTestHarness
{
	internal const string HarnessName = "Unit Testing";

	private GlobalExceptionHandler _globalExceptions;

	private CompositeWorkItem _harnessTasks;

	private WorkItemsManager _dispatcherStack;

	private int _validTestAssemblies;

	private int _knownTestMethods;

	private UnitTestHarnessEvents _events;

	private Queue<LogMessage> _queuedLogMessages;

	private Dispatcher _dispatcher;

	private ITestPage _testPage;

	public List<ScenarioResult> Results { get; private set; }

	public UnitTestLogMessageWriter LogWriter { get; private set; }

	public UnitTestLogicFactory LogicFactory { get; set; }

	public TestHarnessState State { get; set; }

	public IList<LogProvider> LogProviders { get; private set; }

	protected RunDispatcher RunDispatcher { get; set; }

	public IDictionary<string, string> Parameters { get; private set; }

	public UnitTestSettings Settings { get; set; }

	public UnitTestHarnessEvents Events => _events;

	public TestServiceProvider TestService
	{
		get
		{
			if (Settings != null)
			{
				return Settings.TestService;
			}
			return null;
		}
	}

	protected Dispatcher Dispatcher
	{
		get
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Expected Obj, but got Unknown
			if (_dispatcher == null)
			{
				ITestPage testPage = TestPage;
				UIElement val = (UIElement)((testPage is UIElement) ? testPage : null);
				if (val != null)
				{
					_dispatcher = ((DependencyObject)val).Dispatcher;
				}
				else if (Application.Current != null && Application.Current.RootVisual != null)
				{
					_dispatcher = ((DependencyObject)Application.Current.RootVisual).Dispatcher;
				}
				if (_dispatcher == null)
				{
					Rectangle val2 = new Rectangle();
					_dispatcher = ((DependencyObject)val2).Dispatcher;
				}
			}
			return _dispatcher;
		}
	}

	public CompositeWorkItem RootCompositeWorkItem => _harnessTasks;

	public int TestMethodCount => _knownTestMethods;

	public bool InterceptAllExceptions
	{
		get
		{
			return _globalExceptions.AttachGlobalHandler;
		}
		set
		{
			_globalExceptions.AttachGlobalHandler = value;
		}
	}

	public WorkItemsManager DispatcherStack => _dispatcherStack;

	public bool IsDispatcherRunning
	{
		get
		{
			if (RunDispatcher != null)
			{
				return RunDispatcher.IsRunning;
			}
			return false;
		}
		set
		{
			if (RunDispatcher != null)
			{
				RunDispatcher.IsRunning = value;
				OnIsDispatcherRunningChanged(EventArgs.Empty);
			}
		}
	}

	public ITestPage TestPage
	{
		get
		{
			return _testPage;
		}
		set
		{
			_testPage = value;
			if (TestPanelManager == null)
			{
				TestPanelManager = new TestPanelManager();
			}
			TestPanelManager.TestPage = _testPage;
		}
	}

	public TestPanelManager TestPanelManager { get; private set; }

	public event EventHandler Publishing;

	public event EventHandler<TestHarnessCompletedEventArgs> TestHarnessCompleted;

	public event EventHandler<TestAssemblyStartingEventArgs> TestAssemblyStarting;

	public event EventHandler IsDispatcherRunningChanged;

	public event EventHandler<TestAssemblyCompletedEventArgs> TestAssemblyCompleted;

	public event EventHandler<TestClassStartingEventArgs> TestClassStarting;

	public event EventHandler<TestClassCompletedEventArgs> TestClassCompleted;

	public event EventHandler<TestMethodStartingEventArgs> TestMethodStarting;

	public event EventHandler<TestMethodCompletedEventArgs> TestMethodCompleted;

	public event EventHandler<TestRunStartingEventArgs> TestRunStarting;

	public UnitTestHarness()
	{
		_events = new UnitTestHarnessEvents(this);
		State = new TestHarnessState();
		LogProviders = new List<LogProvider>();
		_queuedLogMessages = new Queue<LogMessage>();
		_globalExceptions = new GlobalExceptionHandler(GlobalUnhandledExceptionListener);
		_dispatcherStack = new WorkItemsManager();
		Results = new List<ScenarioResult>();
		LogWriter = new UnitTestLogMessageWriter(this);
		LogicFactory = new UnitTestLogicFactory(this);
	}

	public void AddLogProvider(LogProvider provider)
	{
		LogProviders.Add(provider);
	}

	public void QueueLogMessage(LogMessage message)
	{
		_queuedLogMessages.Enqueue(message);
	}

	public virtual void Run()
	{
		Initialize();
		InitializeLogProviders();
		RestartRunDispatcher();
	}

	protected void RunDispatcherComplete(object sender, EventArgs e)
	{
		RunDispatcher = null;
		OnTestHarnessCompleted();
		PublishResults();
	}

	public virtual void WriteLogFile(string logName, string fileContent)
	{
		if (TestService != null && TestService.HasService(TestServiceFeature.TestReporting))
		{
			TestService.GetService<TestReportingProvider>(TestServiceFeature.TestReporting)?.WriteLog(null, logName, fileContent);
		}
	}

	protected void PublishFinalResult()
	{
		if (TestService != null && TestService.HasService(TestServiceFeature.TestReporting))
		{
			TestReportingProvider service = TestService.GetService<TestReportingProvider>(TestServiceFeature.TestReporting);
			if (service != null)
			{
				int failures = State.Failures;
				int totalScenarios = State.TotalScenarios;
				service.ReportFinalResult(null, State.Failed, failures, totalScenarios, "");
			}
		}
	}

	protected void ProcessLogMessages()
	{
		while (_queuedLogMessages != null && _queuedLogMessages.Count > 0)
		{
			LogMessage logMessage = _queuedLogMessages.Dequeue();
			foreach (LogProvider logProvider in LogProviders)
			{
				logProvider.Process(logMessage);
			}
		}
	}

	private void InitializeSettings(UnitTestSettings settings)
	{
		if (settings != null)
		{
			if (settings.LogProviders != null)
			{
				LogProviders = settings.LogProviders;
			}
			if (settings.Parameters != null)
			{
				Parameters = settings.Parameters;
			}
			Settings = settings;
		}
	}

	private void InitializeLogProviders()
	{
		if (LogProviders == null)
		{
			return;
		}
		foreach (LogProvider logProvider in LogProviders)
		{
			if (logProvider is ITestSettingsLogProvider testSettingsLogProvider)
			{
				testSettingsLogProvider.Initialize(Settings);
			}
		}
	}

	protected void OnTestHarnessCompleted()
	{
		TestHarnessCompleted?.Invoke(this, new TestHarnessCompletedEventArgs(State));
	}

	protected void OnPublishing(EventArgs e)
	{
		Publishing?.Invoke(this, e);
	}

	protected virtual void PublishResults()
	{
		if (IsReportingTestServiceConnected())
		{
			SetOverallStatus("Reporting results...");
		}
		OnPublishing(EventArgs.Empty);
		PublishFinalResults();
	}

	private void PublishFinalResults()
	{
		if (TestService != null && TestService.BusyServiceReferenceCounter > 0)
		{
			if (_harnessTasks == null)
			{
				_harnessTasks = new CompositeWorkItem();
			}
			_harnessTasks.Enqueue(new CallbackWorkItem(() =>
			{
			}));
			_harnessTasks.Enqueue(new CallbackWorkItem(PublishFinalResults));
			if (RunDispatcher == null)
			{
				RunDispatcher = RunDispatcher.Create(RunNextStep, Dispatcher);
				RunDispatcher.Run();
			}
		}
		else
		{
			_harnessTasks = null;
			RunDispatcher = null;
			PublishFinalResult();
			if (IsReportingTestServiceConnected())
			{
				SetOverallStatus("Reporting complete...");
			}
		}
	}

	private bool IsReportingTestServiceConnected()
	{
		if (TestService != null)
		{
			return TestService.HasService(TestServiceFeature.TestReporting);
		}
		return false;
	}

	private void SetOverallStatus(string message)
	{
		LogMessage logMessage = new LogMessage(LogMessageType.TestInfrastructure);
		logMessage.Message = message;
		logMessage.Decorators["UpdateOverallStatus"] = true;
		LogWriter.Enqueue(logMessage);
		ProcessLogMessages();
	}

	public void PrepareCustomTestInstance(CustomFrameworkUnitTest customTest)
	{
		customTest.UnitTestHarness = this;
	}

	public virtual void Initialize()
	{
		Publishing += (object sender, EventArgs args) =>
		{
			ReportCodeCoverage(TestService);
		};
		CreateHarnessTasks();
		if (Settings != null)
		{
			InitializeSettings(Settings);
		}
		InterceptAllExceptions = true;
		LogWriter.TestInfrastructure(UnitTestMessage.UnitTestHarness_Initialize_UnitTestHarnessInitialize);
		PrepareTestAssemblyTasks();
	}

	public virtual void RestartRunDispatcher()
	{
		if (_harnessTasks == null)
		{
			CreateHarnessTasks();
		}
		RunDispatcher = RunDispatcher.Create(RunNextStep, Dispatcher);
		RunDispatcher.Complete += RunDispatcherComplete;
		RunDispatcher.Run();
	}

	public void TrackScenarioResult(ScenarioResult result)
	{
		Results.Add(result);
		State.IncrementTotalScenarios();
		if (result.Result != TestOutcome.Passed)
		{
			State.IncrementFailures();
		}
	}

	protected internal virtual void OnTestAssemblyStarting(TestAssemblyStartingEventArgs e)
	{
		TestAssemblyStarting?.Invoke(this, e);
	}

	protected virtual void OnIsDispatcherRunningChanged(EventArgs e)
	{
		IsDispatcherRunningChanged?.Invoke(this, e);
	}

	protected internal virtual void OnTestAssemblyCompleted(TestAssemblyCompletedEventArgs e)
	{
		TestAssemblyCompleted?.Invoke(this, e);
	}

	protected internal virtual void OnTestClassStarting(TestClassStartingEventArgs e)
	{
		TestClassStarting?.Invoke(this, e);
	}

	protected internal virtual void OnTestClassCompleted(TestClassCompletedEventArgs e)
	{
		TestClassCompleted?.Invoke(this, e);
	}

	protected internal virtual void OnTestMethodStarting(TestMethodStartingEventArgs e)
	{
		TestMethodStarting?.Invoke(this, e);
	}

	protected internal virtual void OnTestMethodCompleted(TestMethodCompletedEventArgs e)
	{
		TestMethodCompleted?.Invoke(this, e);
		if (TestPanelManager != null)
		{
			TestPanelManager.ClearUsedChildren();
		}
	}

	protected internal virtual void OnTestRunStarting(TestRunStartingEventArgs e)
	{
		if (LogWriter != null)
		{
			LogWriter.TestRunFilterSelected(e.TestRunFilter);
		}
		if (e.EnqueuedAssemblies > 0)
		{
			LogWriter.UnitTestHarnessStage(this, "Unit Testing", TestStage.Starting);
		}
		else
		{
			LogWriter.Warning(UnitTestMessage.UnitTestHarness_TestAssembliesNotActionable);
		}
		TestRunStarting?.Invoke(this, e);
	}

	private void ReportCodeCoverage(TestServiceProvider testService)
	{
		if (CodeCoverage.HitBlockCount > 0 && testService != null && testService.HasService(TestServiceFeature.CodeCoverageReporting))
		{
			CodeCoverageProvider service = testService.GetService<CodeCoverageProvider>(TestServiceFeature.CodeCoverageReporting);
			if (service != null)
			{
				string coverageData = CodeCoverage.GetCoverageData();
				service.SaveCoverageData(coverageData, null);
			}
		}
	}

	public void EnqueueTestAssembly(Assembly assembly, TestRunFilter runFilter)
	{
		IAssembly assemblyWrapper = UnitTestProviders.GetAssemblyWrapper(this, assembly);
		if (assemblyWrapper != null)
		{
			EnqueueTestAssembly(assemblyWrapper, runFilter);
		}
	}

	public void EnqueueTestAssembly(IAssembly testAssembly, TestRunFilter runFilter)
	{
		AssemblyManager assemblyManager = LogicFactory.CreateAssemblyManager(testAssembly.Provider, runFilter, testAssembly);
		_harnessTasks.Enqueue(assemblyManager);
		_knownTestMethods += CalculateTotalMethods(assemblyManager, testAssembly, runFilter);
		_validTestAssemblies++;
	}

	protected virtual bool RunNextStep()
	{
		ProcessLogMessages();
		if (RootCompositeWorkItem == null)
		{
			return false;
		}
		return RootCompositeWorkItem.Invoke();
	}

	protected virtual TestRunFilter CreateTestRunFilter(UnitTestSettings settings)
	{
		if (!string.IsNullOrEmpty(settings.TagExpression))
		{
			return new TagTestRunFilter(settings, this, settings.TagExpression);
		}
		return new TestRunFilter(settings, this);
	}

	private void PrepareTestAssemblyTasks()
	{
		UnitTestSettings settings = Settings;
		TestRunFilter testRunFilter = CreateTestRunFilter(settings);
		foreach (Assembly testAssembly in Settings.TestAssemblies)
		{
			EnqueueTestAssembly(testAssembly, testRunFilter);
		}
		TestRunStartingEventArgs e = new TestRunStartingEventArgs(settings, testRunFilter);
		e.TestHarnessName = "Unit Testing";
		e.EnqueuedAssemblies = _validTestAssemblies;
		TestRunStartingEventArgs e2 = e;
		OnTestRunStarting(e2);
	}

	private static int CalculateTotalMethods(AssemblyManager assemblyManager, IAssembly assembly, TestRunFilter filter)
	{
		int num = 0;
		List<ITestClass> testClasses = filter.GetTestClasses(assembly, assemblyManager.ClassInstances);
		foreach (ITestClass item in testClasses)
		{
			object instance = assemblyManager.ClassInstances.GetInstance(item.Type);
			num += filter.GetTestMethods(item, instance).Count;
		}
		return num;
	}

	private void HarnessComplete(object sender, EventArgs e)
	{
		LogWriter.UnitTestHarnessStage(this, "Unit Testing", TestStage.Finishing);
		_harnessTasks = null;
	}

	private void GlobalUnhandledExceptionListener(object sender, EventArgs e)
	{
		if (DispatcherStack.CurrentCompositeWorkItem != null)
		{
			CompositeWorkItem currentCompositeWorkItem = DispatcherStack.CurrentCompositeWorkItem;
			Exception exceptionObject = GlobalExceptionHandler.GetExceptionObject(e);
			currentCompositeWorkItem.WorkItemException(exceptionObject);
			GlobalExceptionHandler.ChangeExceptionBubbling(e, exceptionHandled: true);
		}
		else
		{
			GlobalExceptionHandler.ChangeExceptionBubbling(e, exceptionHandled: false);
		}
	}

	private void CreateHarnessTasks()
	{
		_harnessTasks = new CompositeWorkItem();
		_harnessTasks.Complete += HarnessComplete;
	}
}
