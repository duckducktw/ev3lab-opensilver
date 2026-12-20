using System;

namespace Microsoft.Silverlight.Testing.Harness;

public class UnitTestHarnessEvents
{
	private UnitTestHarness _harness;

	public UnitTestHarnessEvents(UnitTestHarness harness)
	{
		if (harness == null)
		{
			throw new ArgumentNullException("harness");
		}
		_harness = harness;
	}

	public void SendTestAssemblyStarting(TestAssemblyStartingEventArgs e)
	{
		_harness.OnTestAssemblyStarting(e);
	}

	public void SendTestAssemblyCompleted(TestAssemblyCompletedEventArgs e)
	{
		_harness.OnTestAssemblyCompleted(e);
	}

	public void SendTestClassStarting(TestClassStartingEventArgs e)
	{
		_harness.OnTestClassStarting(e);
	}

	public void SendTestClassCompleted(TestClassCompletedEventArgs e)
	{
		_harness.OnTestClassCompleted(e);
	}

	public void SendTestMethodStarting(TestMethodStartingEventArgs e)
	{
		_harness.OnTestMethodStarting(e);
	}

	public void SendTestMethodCompleted(TestMethodCompletedEventArgs e)
	{
		_harness.OnTestMethodCompleted(e);
	}

	public void SendTestRunStarting(TestRunStartingEventArgs e)
	{
		_harness.OnTestRunStarting(e);
	}
}
