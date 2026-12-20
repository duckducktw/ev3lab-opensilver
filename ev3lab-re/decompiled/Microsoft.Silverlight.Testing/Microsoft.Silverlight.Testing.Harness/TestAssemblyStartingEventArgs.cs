using Microsoft.Silverlight.Testing.UnitTesting.Metadata;

namespace Microsoft.Silverlight.Testing.Harness;

public class TestAssemblyStartingEventArgs : UnitTestHarnessEventArgs
{
	public IAssembly Assembly { get; private set; }

	public TestAssemblyStartingEventArgs(IAssembly assembly, UnitTestHarness harness)
		: base(harness)
	{
		Assembly = assembly;
	}
}
