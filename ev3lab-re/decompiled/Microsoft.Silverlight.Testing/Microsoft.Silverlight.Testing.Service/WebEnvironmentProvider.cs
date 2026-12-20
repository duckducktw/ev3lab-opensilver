using System;

namespace Microsoft.Silverlight.Testing.Service;

public class WebEnvironmentProvider : EnvironmentProvider
{
	private const string MethodName_GetEnvironmentVariable = "getEnvironmentVariable";

	public WebEnvironmentProvider(SilverlightTestService testService)
		: base(testService)
	{
	}

	public override void GetEnvironmentVariable(string name, Action<ServiceResult> callback)
	{
		((SilverlightTestService)TestService).WebService.CallMethod("getEnvironmentVariable", WebTestService.Dictionary("name", name), callback);
	}
}
