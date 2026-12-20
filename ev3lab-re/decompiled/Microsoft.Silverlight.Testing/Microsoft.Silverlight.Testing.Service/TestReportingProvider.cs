using System;
using Microsoft.Silverlight.Testing.Harness;

namespace Microsoft.Silverlight.Testing.Service;

public abstract class TestReportingProvider : ProviderBase
{
	protected TestReportingProvider(TestServiceProvider testService)
		: base(testService, "TestReporting")
	{
	}

	public virtual void WriteLog(Action<ServiceResult> callback, string logName, string content)
	{
		ProviderBase.Callback(callback, ServiceResult.CreateExceptionalResult(new NotSupportedException()));
	}

	public virtual void ReportFinalResult(Action<ServiceResult> callback, bool failure, int failures, int totalScenarios, string message)
	{
		ProviderBase.Callback(callback, ServiceResult.CreateExceptionalResult(new NotSupportedException()));
	}
}
