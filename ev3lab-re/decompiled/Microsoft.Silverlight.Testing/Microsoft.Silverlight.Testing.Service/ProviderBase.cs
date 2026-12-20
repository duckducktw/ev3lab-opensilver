using System;
using System.Reflection;
using Microsoft.Silverlight.Testing.Harness;

namespace Microsoft.Silverlight.Testing.Service;

public abstract class ProviderBase
{
	public string DisplayName { get; protected set; }

	public TestServiceProvider TestService { get; private set; }

	public bool Initialized { get; private set; }

	public event EventHandler InitializeCompleted;

	protected ProviderBase(TestServiceProvider provider, string displayName)
	{
		DisplayName = displayName;
		TestService = provider ?? (this as TestServiceProvider);
	}

	public virtual void Initialize()
	{
		Initialized = true;
		OnInitializeCompleted();
	}

	protected void IncrementBusyServiceCounter()
	{
		if (TestService != null)
		{
			TestService.BusyServiceReferenceCounter++;
		}
	}

	protected void DecrementBusyServiceCounter()
	{
		if (TestService != null)
		{
			TestService.BusyServiceReferenceCounter--;
		}
	}

	public void InvokeMethod(string methodName, params object[] parameters)
	{
		MethodInfo method = GetType().GetMethod(methodName);
		method.Invoke(this, parameters);
	}

	protected void OnInitializeCompleted()
	{
		if (InitializeCompleted != null)
		{
			InitializeCompleted(this, EventArgs.Empty);
		}
	}

	protected static void Callback(Action<ServiceResult> action, ServiceResult result)
	{
		action?.Invoke(result);
	}
}
