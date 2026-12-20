using System;
using Microsoft.Silverlight.Testing.Harness;

namespace Microsoft.Silverlight.Testing.Service;

public class EnvironmentProvider : ProviderBase
{
	public EnvironmentProvider(TestServiceProvider testService)
		: base(testService, "Environment")
	{
	}

	public virtual void GetEnvironmentVariable(string name, Action<ServiceResult> callback)
	{
		ProviderBase.Callback(callback, ServiceResult.CreateExceptionalResult(new NotSupportedException("Environment is not yet implemented.")));
	}
}
