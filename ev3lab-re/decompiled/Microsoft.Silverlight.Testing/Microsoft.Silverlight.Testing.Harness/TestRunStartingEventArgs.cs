using System;

namespace Microsoft.Silverlight.Testing.Harness;

public class TestRunStartingEventArgs : EventArgs
{
	public UnitTestSettings Settings { get; private set; }

	public TestRunFilter TestRunFilter { get; private set; }

	public string TestHarnessName { get; set; }

	public int EnqueuedAssemblies { get; set; }

	public TestRunStartingEventArgs(UnitTestSettings settings, TestRunFilter filter)
	{
		Settings = settings;
		TestRunFilter = filter;
	}
}
