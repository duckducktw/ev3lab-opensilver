using System;

namespace Microsoft.Silverlight.Testing.Harness;

public class UnitTestHarnessEventArgs : EventArgs
{
	public UnitTestHarness UnitTestHarness { get; private set; }

	public UnitTestHarnessEventArgs(UnitTestHarness harness)
	{
		UnitTestHarness = harness;
	}
}
