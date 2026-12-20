using System;
using System.Globalization;
using System.Reflection;
using Microsoft.Silverlight.Testing.UnitTesting.Metadata;

namespace Microsoft.Silverlight.Testing.Harness;

public class MethodContainer : CompositeWorkItem
{
	private DateTime _timeout = DateTime.MaxValue;

	private ITestMethod _method;

	private MethodInvokeWorkItem _methodTask;

	private MethodInfo _methodInfo;

	public MethodInfo MethodInfo => _methodInfo;

	private MethodContainer()
	{
	}

	public MethodContainer(object instance, MethodInfo method, ITestMethod testMethod)
	{
		_methodTask = new MethodInvokeWorkItem(instance, method, testMethod);
		_methodInfo = method;
		_method = testMethod;
	}

	public override bool Invoke()
	{
		if (DateTime.Now > _timeout)
		{
			OnUnhandledException(new TimeoutException(string.Format(CultureInfo.CurrentUICulture, "A timeout has occurred. The test method did not complete after {0} milliseconds.", new object[1] { _method.Timeout.Value })));
			WorkItemComplete();
		}
		return base.Invoke();
	}

	protected override void FirstInvoke()
	{
		if (_method != null && _method.Timeout.HasValue)
		{
			_timeout = DateTime.Now + TimeSpan.FromMilliseconds((double)_method.Timeout.Value);
		}
		Enqueue(_methodTask);
	}
}
