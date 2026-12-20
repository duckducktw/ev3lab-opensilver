using System;
using System.Collections.Generic;
using Microsoft.Silverlight.Testing.Harness;

namespace Microsoft.Silverlight.Testing.Service;

public class WebCodeCoverageProvider : CodeCoverageProvider
{
	private const string MethodName_SaveCodeCoverage = "saveCodeCoverageBase64";

	public WebCodeCoverageProvider(TestServiceProvider testService)
		: base(testService)
	{
	}

	public override void SaveCoverageData(string data, Action<ServiceResult> callback)
	{
		string uniqueTestRunIdentifier = TestService.UniqueTestRunIdentifier;
		Dictionary<string, string> arguments = (string.IsNullOrEmpty(uniqueTestRunIdentifier) ? WebTestService.Dictionary(new object[0]) : WebTestService.Dictionary("guid", uniqueTestRunIdentifier));
		IncrementBusyServiceCounter();
		((SilverlightTestService)TestService).WebService.CallMethod("saveCodeCoverageBase64", arguments, data, (ServiceResult sr) =>
		{
			if (callback != null)
			{
				callback(sr);
			}
			DecrementBusyServiceCounter();
		});
	}
}
