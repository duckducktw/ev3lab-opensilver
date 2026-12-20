using Microsoft.Silverlight.Testing.UnitTesting.Metadata;

namespace Microsoft.Silverlight.Testing.Harness;

public class TestClassCompletedEventArgs : UnitTestHarnessEventArgs
{
	public ITestClass TestClass { get; private set; }

	public TestClassCompletedEventArgs(ITestClass testClass, UnitTestHarness harness)
		: base(harness)
	{
		TestClass = testClass;
	}
}
