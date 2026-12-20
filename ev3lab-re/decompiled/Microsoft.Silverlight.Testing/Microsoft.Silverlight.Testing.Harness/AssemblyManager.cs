using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using Microsoft.Silverlight.Testing.UnitTesting.Metadata;

namespace Microsoft.Silverlight.Testing.Harness;

public class AssemblyManager : UnitTestCompositeWorkItem
{
	private TestRunFilter _filter;

	private IAssembly _assembly;

	private CompositeWorkItem _testClasses;

	internal TestClassInstanceDictionary ClassInstances { get; private set; }

	public AssemblyManager(TestRunFilter runFilter, UnitTestHarness testHarness, IUnitTestProvider provider, IAssembly testAssembly)
		: base(testHarness, provider)
	{
		_filter = runFilter;
		_assembly = testAssembly;
		_testClasses = new CompositeWorkItem();
		ClassInstances = new TestClassInstanceDictionary();
	}

	protected override void FirstInvoke()
	{
		LogWriter.GranularAssemblyTestStage(_assembly, TestGranularity.TestGroup, TestStage.Starting);
		TestHarness.Events.SendTestAssemblyStarting(new TestAssemblyStartingEventArgs(_assembly, TestHarness));
		EnqueueAssemblyInitialize();
		EnqueueTestClasses();
		EnqueueAssemblyCleanup();
		Complete += (object sender, EventArgs e) =>
		{
			LogWriter.GranularAssemblyTestStage(_assembly, TestGranularity.TestGroup, TestStage.Finishing);
			TestHarness.Events.SendTestAssemblyCompleted(new TestAssemblyCompletedEventArgs(_assembly, TestHarness));
		};
	}

	private void EnqueueAssemblyInitialize()
	{
		if (Provider.HasCapability(UnitTestProviderCapabilities.AssemblySupportsInitializeMethod) && (object)_assembly.AssemblyInitializeMethod != null)
		{
			EnqueueMethodDispatcher(_assembly.AssemblyInitializeMethod);
		}
	}

	private void EnqueueAssemblyCleanup()
	{
		if (Provider.HasCapability(UnitTestProviderCapabilities.AssemblySupportsCleanupMethod) && (object)_assembly.AssemblyCleanupMethod != null)
		{
			EnqueueMethodDispatcher(_assembly.AssemblyCleanupMethod);
		}
	}

	private void EnqueueTestClasses()
	{
		IList<ITestClass> testClasses = _filter.GetTestClasses(_assembly, ClassInstances);
		foreach (ITestClass item in testClasses)
		{
			_testClasses.Enqueue(TestHarness.LogicFactory.CreateTestClassManager(Provider, _filter, item, ClassInstances.GetInstance(item.Type)));
		}
		Enqueue(_testClasses);
	}

	private void EnqueueMethodDispatcher(MethodInfo method)
	{
		object instance = ClassInstances.GetInstance(method.ReflectedType);
		if (instance == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Object of type {0} could not be instantiated.", new object[1] { method.ReflectedType.ToString() }));
		}
		if (instance is CustomFrameworkUnitTest customTest)
		{
			TestHarness.PrepareCustomTestInstance(customTest);
		}
		Enqueue(new UnitTestMethodContainer(TestHarness, instance, method, null, TestGranularity.TestScenario));
	}
}
