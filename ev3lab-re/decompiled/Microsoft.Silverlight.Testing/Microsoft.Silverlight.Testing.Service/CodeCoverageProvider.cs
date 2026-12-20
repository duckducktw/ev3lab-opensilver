using System;
using Microsoft.Silverlight.Testing.Harness;

namespace Microsoft.Silverlight.Testing.Service;

public class CodeCoverageProvider : ProviderBase
{
	public CodeCoverageProvider(TestServiceProvider testService)
		: base(testService, "CodeCoverage")
	{
	}

	public virtual void SaveCoverageData(string data, Action<ServiceResult> callback)
	{
		ProviderBase.Callback(callback, ServiceResult.CreateExceptionalResult(new NotSupportedException("This feature is not currently supported.")));
	}
}
