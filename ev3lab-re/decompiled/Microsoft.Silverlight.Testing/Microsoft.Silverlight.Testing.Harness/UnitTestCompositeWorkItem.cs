using System;
using Microsoft.Silverlight.Testing.Properties;
using Microsoft.Silverlight.Testing.UnitTesting.Metadata;

namespace Microsoft.Silverlight.Testing.Harness;

public abstract class UnitTestCompositeWorkItem : CompositeWorkItem
{
	private IUnitTestProvider _provider;

	protected UnitTestLogMessageWriter LogWriter => TestHarness.LogWriter;

	public UnitTestHarness TestHarness { get; protected set; }

	protected IUnitTestProvider Provider => _provider;

	protected UnitTestCompositeWorkItem(UnitTestHarness testHarness, IUnitTestProvider unitTestProvider)
	{
		_provider = unitTestProvider;
		TestHarness = testHarness;
		if (TestHarness == null)
		{
			throw new InvalidOperationException(UnitTestMessage.UnitTestCompositeWorkItem_ctor_NoTestHarness);
		}
	}

	protected void LogMessage(LogMessage message)
	{
		LogWriter.Enqueue(message);
	}

	protected void LogMessage(string harnessInformation)
	{
		LogWriter.TestExecution(harnessInformation);
	}
}
