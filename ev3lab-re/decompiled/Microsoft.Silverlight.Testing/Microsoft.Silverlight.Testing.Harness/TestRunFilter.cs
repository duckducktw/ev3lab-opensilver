using System.Collections.Generic;
using System.Linq;
using Microsoft.Silverlight.Testing.UnitTesting.Metadata;

namespace Microsoft.Silverlight.Testing.Harness;

public class TestRunFilter
{
	private const string DefaultTestRunName = "Unit Test Run";

	private UnitTestSettings _settings;

	public string TestRunName { get; protected set; }

	protected UnitTestHarness UnitTestHarness { get; private set; }

	public TestRunFilter(UnitTestSettings settings, UnitTestHarness harness)
	{
		TestRunName = "Unit Test Run";
		_settings = settings;
		UnitTestHarness = harness;
	}

	public virtual List<ITestClass> GetTestClasses(IAssembly assembly, TestClassInstanceDictionary instances)
	{
		List<ITestClass> list = new List<ITestClass>(assembly.GetTestClasses());
		FilterTestClasses(list, instances);
		SortTestClasses(list);
		return list;
	}

	protected void SortTestClasses(IList<ITestClass> tests)
	{
		if (_settings != null)
		{
			TestAssemblyHelper.SortTestClasses(tests);
		}
	}

	protected void FilterTestClasses(IList<ITestClass> classes, TestClassInstanceDictionary instances)
	{
		FilterExclusiveTestClasses(classes, instances);
		FilterLegacyTestClasses(classes, instances);
		FilterCustomTestClasses(classes, instances);
	}

	protected virtual void FilterCustomTestClasses(IList<ITestClass> classes, TestClassInstanceDictionary instances)
	{
	}

	protected virtual void FilterLegacyTestClasses(IList<ITestClass> classes, TestClassInstanceDictionary instances)
	{
		if (_settings != null && _settings.TestClassesToRun != null)
		{
			TestClassHelper.FilterTestsToRun(classes, _settings.TestClassesToRun);
		}
		if (_settings != null && _settings.Parameters != null)
		{
			TestClassHelper.FilterByFilterClassParameter(_settings.Parameters, classes);
		}
	}

	protected virtual void FilterExclusiveTestClasses(IList<ITestClass> classes, TestClassInstanceDictionary instances)
	{
		TestClassHelper.FilterExclusiveClasses(classes, UnitTestHarness.LogWriter);
	}

	public virtual List<ITestMethod> GetTestMethods(ITestClass test, object instance)
	{
		List<ITestMethod> list = new List<ITestMethod>(test.GetTestMethods());
		if (instance is IProvideDynamicTestMethods provideDynamicTestMethods)
		{
			IEnumerable<ITestMethod> dynamicTestMethods = provideDynamicTestMethods.GetDynamicTestMethods();
			if (dynamicTestMethods != null)
			{
				list.AddRange(dynamicTestMethods);
			}
		}
		FilterTestMethods(list);
		SortTestMethods(list);
		return list;
	}

	protected void FilterTestMethods(IList<ITestMethod> methods)
	{
		FilterExclusiveTestMethods(methods);
		FilterCustomTestMethods(methods);
	}

	protected virtual void FilterCustomTestMethods(IList<ITestMethod> methods)
	{
	}

	protected virtual void FilterExclusiveTestMethods(IList<ITestMethod> methods)
	{
		TestMethodHelper.FilterExclusiveMethods(methods, UnitTestHarness.LogWriter);
	}

	protected void SortTestMethods(IList<ITestMethod> methods)
	{
		if (_settings.SortTestMethods)
		{
			methods.Replace(methods.OrderBy((ITestMethod m) => m.Name));
		}
	}
}
