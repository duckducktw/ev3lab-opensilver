using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Silverlight.Testing.Properties;
using Microsoft.Silverlight.Testing.UnitTesting.Metadata;

namespace Microsoft.Silverlight.Testing.Harness;

public class TestMethodManager : UnitTestCompositeWorkItem
{
	private ITestClass _testClass;

	private ITestMethod _testMethod;

	private object _instance;

	private ScenarioResult _result;

	private DateTime _started;

	private List<string> _output;

	private bool _bugAttributePresent;

	private UnitTestMethodContainer _mainTestMethodContainer;

	private bool BugAttributeProcessed { get; set; }

	public List<string> WriteLineOutput => _output;

	public TestMethodManager(UnitTestHarness testHarness, ITestClass testClass, ITestMethod testMethod, object instance, IUnitTestProvider provider)
		: base(testHarness, provider)
	{
		_testClass = testClass;
		_testMethod = testMethod;
		_instance = instance;
	}

	private void LogStartMessage()
	{
		LogWriter.TestMethodStage(_testMethod, TestStage.Starting);
		TestHarness.Events.SendTestMethodStarting(new TestMethodStartingEventArgs(_testMethod, _testClass, TestHarness));
	}

	private void LogEndMessage()
	{
		LogWriter.TestMethodStage(_testMethod, TestStage.Finishing);
	}

	protected virtual void OnWriteLine(StringEventArgs e)
	{
		if (_output == null)
		{
			_output = new List<string> { e.Value };
		}
		else
		{
			_output.Add(e.Value);
		}
		LogWriter.DebugWriteLine(e.Value);
	}

	protected override void FirstInvoke()
	{
		if (Provider.HasCapability(UnitTestProviderCapabilities.MethodCanIgnore) && _testMethod.Ignore)
		{
			LogWriter.Ignore(TestGranularity.TestScenario, _testMethod.Name);
			return;
		}
		_testMethod.DecorateInstance(_instance);
		_testMethod.WriteLine += (object sender, StringEventArgs e) =>
		{
			OnWriteLine(e);
		};
		LogStartMessage();
		ICollection<Attribute> attributes = ReflectionUtility.GetAttributes(_testMethod, typeof(BugAttribute), inherit: false);
		if (attributes != null && attributes.Count > 0)
		{
			foreach (Attribute item in attributes)
			{
				BugAttribute bugAttribute = item as BugAttribute;
				if (!bugAttribute.Fixed)
				{
					_bugAttributePresent = true;
					LogWriter.KnownIssue(bugAttribute.Description);
				}
			}
		}
		if ((object)_testClass.TestInitializeMethod != null)
		{
			EnqueueMethodDispatcher(_testClass.TestInitializeMethod);
		}
		EnqueueQuick(() =>
		{
			_started = DateTime.Now;
		});
		_mainTestMethodContainer = new UnitTestMethodContainer(TestHarness, _instance, _testMethod.Method, _testMethod, TestGranularity.TestScenario);
		_mainTestMethodContainer.UnhandledException += UnhandledMethodException;
		_mainTestMethodContainer.Complete += CompleteMethod;
		Enqueue(_mainTestMethodContainer);
		if ((object)_testClass.TestCleanupMethod != null)
		{
			EnqueueMethodDispatcher(_testClass.TestCleanupMethod);
		}
		EnqueueQuick(LogEndMessage);
	}

	private void SetResultTimes()
	{
		_result.Started = _started;
		_result.Finished = DateTime.Now;
	}

	private void CreateNewResult(TestOutcome outcome)
	{
		_result = new ScenarioResult(_testMethod, _testClass, outcome, null);
		SetResultTimes();
	}

	private void CompleteMethod(object sender, EventArgs e)
	{
		if (_testMethod.ExpectedException != null && _result == null)
		{
			CreateNewResult(TestOutcome.Failed);
			if (!_bugAttributePresent)
			{
				LogWriter.NoExceptionWhenExpected(_testMethod.ExpectedException.ExceptionType, _testClass, _testMethod);
			}
		}
		if (_result == null)
		{
			CreateNewResult(TestOutcome.Passed);
		}
		if (_bugAttributePresent && !BugAttributeProcessed)
		{
			BugAttributeProcessed = true;
			bool flag = _result.Result == TestOutcome.Failed;
			TestOutcome result = ((!flag) ? TestOutcome.Failed : TestOutcome.Passed);
			_result.Result = result;
			if (!flag)
			{
				LogWriter.Warning(UnitTestMessage.TestMethodManager_CompleteMethod_UnVerifiedBug);
			}
		}
		LogWriter.TestResult(_result);
		TestHarness.TrackScenarioResult(_result);
		TestHarness.Events.SendTestMethodCompleted(new TestMethodCompletedEventArgs(_result));
	}

	private void UnhandledMethodException(object sender, UnhandledExceptionEventArgs e)
	{
		Exception ex = (Exception)e.ExceptionObject;
		IExpectedException expectedException = _testMethod.ExpectedException;
		Type type = expectedException?.ExceptionType;
		if (ex == null)
		{
			throw new InvalidOperationException();
		}
		if ((object)ex.GetType() == typeof(TargetInvocationException) && ex.InnerException != null)
		{
			ex = ex.InnerException;
		}
		TestOutcome result = ((ex is TimeoutException) ? TestOutcome.Timeout : ((!ex.Message.Contains("Inconclusive")) ? TestOutcome.Failed : TestOutcome.Inconclusive));
		if (expectedException != null)
		{
			Type type2 = ex.GetType();
			if ((object)type2 == type || type2.IsSubclassOf(type))
			{
				result = TestOutcome.Passed;
			}
			else
			{
				LogWriter.IncorrectException(_testMethod.ExpectedException.ExceptionType, type2, _testClass, _testMethod);
				LogWriter.LogException(ex, _testClass, _testMethod);
			}
		}
		else
		{
			LogWriter.LogException(ex, _testClass, _testMethod);
		}
		_result = new ScenarioResult(_testMethod, _testClass, result, ex);
		SetResultTimes();
		if (_mainTestMethodContainer.RemainingWork)
		{
			while (_mainTestMethodContainer.RemainingWork)
			{
				_mainTestMethodContainer.Dequeue();
			}
		}
	}

	private void EnqueueMethodDispatcher(MethodInfo method)
	{
		Enqueue(new UnitTestMethodContainer(TestHarness, _instance, method, null, TestGranularity.TestScenario));
	}
}
