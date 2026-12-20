using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Silverlight.Testing.Harness;

namespace Microsoft.Silverlight.Testing.Service;

public class WebTestReportingProvider : TestReportingProvider
{
	private const string MethodName_ReportTestResults = "reportTestResults";

	private const string MethodName_WriteLog = "saveLogFile";

	public WebTestReportingProvider(TestServiceProvider testService)
		: base(testService)
	{
	}

	public override void WriteLog(Action<ServiceResult> callback, string logName, string content)
	{
		string uniqueTestRunIdentifier = TestService.UniqueTestRunIdentifier;
		Dictionary<string, string> arguments = (string.IsNullOrEmpty(uniqueTestRunIdentifier) ? WebTestService.Dictionary("logName", logName) : WebTestService.Dictionary("guid", uniqueTestRunIdentifier, "logName", logName));
		IncrementBusyServiceCounter();
		((SilverlightTestService)TestService).WebService.CallMethod("saveLogFile", arguments, content, (ServiceResult sr) =>
		{
			if (callback != null)
			{
				callback(sr);
			}
			DecrementBusyServiceCounter();
		});
	}

	public override void ReportFinalResult(Action<ServiceResult> callback, bool failure, int failures, int totalScenarios, string message)
	{
		string uniqueTestRunIdentifier = TestService.UniqueTestRunIdentifier;
		if (!string.IsNullOrEmpty(uniqueTestRunIdentifier))
		{
			Dictionary<string, string> arguments = WebTestService.Dictionary("failure", failure.ToString(CultureInfo.InvariantCulture), "total", totalScenarios.ToString(CultureInfo.InvariantCulture), "failures", failures.ToString(CultureInfo.InvariantCulture), "guid", uniqueTestRunIdentifier);
			((SilverlightTestService)TestService).WebService.CallMethod("reportTestResults", arguments, callback);
		}
	}
}
