using System;
using System.Reflection;
using Microsoft.Silverlight.Testing.UnitTesting.Metadata;

namespace Microsoft.Silverlight.Testing.Harness;

public class UnitTestMethodContainer : MethodContainer
{
	private UnitTestHarness _harness;

	private TestGranularity _granularity;

	private ITestMethod _testMethod;

	public UnitTestMethodContainer(UnitTestHarness testHarness, object instance, MethodInfo method, ITestMethod testMethod, TestGranularity granularity)
		: base(instance, method, testMethod)
	{
		_granularity = granularity;
		_harness = testHarness;
		_testMethod = testMethod;
	}

	protected override void FirstInvoke()
	{
		if (_harness != null && SupportsWorkItemQueue())
		{
			FinishWhenEmpty = false;
			_harness.DispatcherStack.Push(this);
			Complete += (object sender, EventArgs e) =>
			{
				_harness.DispatcherStack.Pop();
			};
		}
		base.FirstInvoke();
	}

	private bool SupportsWorkItemQueue()
	{
		if (_testMethod != null)
		{
			return ReflectionUtility.HasAttribute(_testMethod, typeof(AsynchronousAttribute));
		}
		if ((object)MethodInfo != null)
		{
			return ReflectionUtility.HasAttribute(MethodInfo, typeof(AsynchronousAttribute));
		}
		return false;
	}
}
