using Microsoft.Silverlight.Testing.UnitTesting.Metadata;

namespace Microsoft.Silverlight.Testing.Harness;

public class TestClassStartingEventArgs : UnitTestHarnessEventArgs
{
	public ITestClass TestClass { get; private set; }

	public TestClassStartingEventArgs(ITestClass testClass, UnitTestHarness harness)
		: base(harness)
	{
		TestClass = testClass;
	}
}
