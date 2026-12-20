using System.Collections.Generic;
using System.Reflection;
using Microsoft.Silverlight.Testing.UnitTesting.Metadata;

namespace Microsoft.Silverlight.Testing.Harness;

public class TestClassManager : UnitTestCompositeWorkItem
{
	private TestRunFilter _filter;

	private ITestClass _testClass;

	private CompositeWorkItem _testExecutionQueue;

	private object _instance;

	public TestClassManager(TestRunFilter filter, UnitTestHarness testHarness, ITestClass testClass, object instance, IUnitTestProvider provider)
		: base(testHarness, provider)
	{
		_filter = filter;
		_testClass = testClass;
		_testExecutionQueue = new CompositeWorkItem();
		_instance = instance;
	}

	protected override void FirstInvoke()
	{
		if (Provider.HasCapability(UnitTestProviderCapabilities.ClassCanIgnore) && _testClass.Ignore)
		{
			LogWriter.Ignore(TestGranularity.Test, _testClass.Name);
			return;
		}
		PrepareInstance();
		PopulateTestMethods();
		EnqueueQuick(() =>
		{
			LogWriter.TestClassStage(_testClass, TestStage.Starting);
			TestHarness.Events.SendTestClassStarting(new TestClassStartingEventArgs(_testClass, TestHarness));
		});
		EnqueueTestClassInitialize();
		Enqueue(_testExecutionQueue);
		EnqueueTestClassCleanup();
		EnqueueQuick(() =>
		{
			LogWriter.TestClassStage(_testClass, TestStage.Finishing);
			TestHarness.Events.SendTestClassCompleted(new TestClassCompletedEventArgs(_testClass, TestHarness));
		});
	}

	private void PrepareInstance()
	{
		if (((_instance != null) & (TestHarness != null)) && _instance is CustomFrameworkUnitTest)
		{
			TestHarness.PrepareCustomTestInstance((CustomFrameworkUnitTest)_instance);
		}
	}

	private void EnqueueTestClassInitialize()
	{
		if ((object)_testClass.ClassInitializeMethod != null)
		{
			EnqueueMethodDispatcher(_testClass.ClassInitializeMethod);
		}
	}

	private void EnqueueTestClassCleanup()
	{
		if ((object)_testClass.ClassCleanupMethod != null)
		{
			EnqueueMethodDispatcher(_testClass.ClassCleanupMethod);
		}
	}

	private void PopulateTestMethods()
	{
		List<ITestMethod> testMethods = _filter.GetTestMethods(_testClass, _instance);
		foreach (ITestMethod item in testMethods)
		{
			_testExecutionQueue.Enqueue(new TestMethodManager(TestHarness, _testClass, item, _instance, Provider));
		}
	}

	private void EnqueueMethodDispatcher(MethodInfo method)
	{
		Enqueue(new UnitTestMethodContainer(TestHarness, _instance, method, null, TestGranularity.TestScenario));
	}
}
