using Microsoft.Silverlight.Testing.UnitTesting.Metadata;

namespace Microsoft.Silverlight.Testing.Harness;

public class TestMethodStartingEventArgs : UnitTestHarnessEventArgs
{
	public ITestMethod TestMethod { get; private set; }

	public ITestClass TestClass { get; private set; }

	public TestMethodStartingEventArgs(ITestMethod testMethod, ITestClass testClass, UnitTestHarness harness)
		: base(harness)
	{
		TestMethod = testMethod;
		TestClass = testClass;
	}
}
