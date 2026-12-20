using System;

namespace Microsoft.Silverlight.Testing.Harness;

public class TestHarnessCompletedEventArgs : EventArgs
{
	public TestHarnessState State { get; private set; }

	public TestHarnessCompletedEventArgs(TestHarnessState testHarnessState)
	{
		State = testHarnessState;
	}
}
