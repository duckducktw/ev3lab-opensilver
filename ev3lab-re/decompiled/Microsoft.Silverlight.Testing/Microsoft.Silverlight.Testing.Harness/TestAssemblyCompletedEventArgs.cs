using Microsoft.Silverlight.Testing.UnitTesting.Metadata;

namespace Microsoft.Silverlight.Testing.Harness;

public class TestAssemblyCompletedEventArgs : UnitTestHarnessEventArgs
{
	public IAssembly Assembly { get; private set; }

	public TestAssemblyCompletedEventArgs(IAssembly assembly, UnitTestHarness harness)
		: base(harness)
	{
		Assembly = assembly;
	}
}
