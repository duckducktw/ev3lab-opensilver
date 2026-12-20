using System.Collections.Generic;
using Microsoft.Silverlight.Testing.UnitTesting.Metadata;

namespace Microsoft.Silverlight.Testing.Harness;

public class RetryTestRunFilter : TestRunFilter
{
	private ITestClass _test;

	private ITestMethod _method;

	public RetryTestRunFilter(ITestClass test, ITestMethod method)
		: base(null, null)
	{
		TestRunName = "Retry of " + test.Name + " " + method.Name;
		_test = test;
		_method = method;
	}

	public override List<ITestClass> GetTestClasses(IAssembly assembly, TestClassInstanceDictionary instances)
	{
		List<ITestClass> list = new List<ITestClass>();
		list.Add(_test);
		return list;
	}

	public override List<ITestMethod> GetTestMethods(ITestClass test, object instance)
	{
		List<ITestMethod> list = new List<ITestMethod>();
		list.Add(_method);
		return list;
	}
}
