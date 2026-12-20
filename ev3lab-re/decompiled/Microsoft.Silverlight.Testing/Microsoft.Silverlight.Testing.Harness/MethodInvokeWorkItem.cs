using System.Reflection;
using Microsoft.Silverlight.Testing.UnitTesting.Metadata;

namespace Microsoft.Silverlight.Testing.Harness;

public class MethodInvokeWorkItem : WorkItem
{
	private static readonly object[] None = new object[0];

	private object _instance;

	private MethodInfo _method;

	private ITestMethod _testMethod;

	public MethodInvokeWorkItem(object instance, MethodInfo method, ITestMethod testMethod)
	{
		_instance = instance;
		_method = method;
		_testMethod = testMethod;
	}

	public override bool Invoke()
	{
		if (_testMethod != null)
		{
			_testMethod.Invoke(_instance);
		}
		else if ((object)_method != null)
		{
			_method.Invoke(_instance, None);
		}
		WorkItemComplete();
		return base.Invoke();
	}
}
