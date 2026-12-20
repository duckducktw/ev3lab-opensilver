using Microsoft.Silverlight.Testing.UnitTesting.Metadata;

namespace Microsoft.Silverlight.Testing.Harness;

public class UnitTestLogicFactory
{
	private UnitTestHarness _harness;

	public UnitTestLogicFactory(UnitTestHarness harness)
	{
		_harness = harness;
	}

	public AssemblyManager CreateAssemblyManager(IUnitTestProvider provider, TestRunFilter filter, IAssembly assembly)
	{
		return new AssemblyManager(filter, _harness, provider, assembly);
	}

	public TestClassManager CreateTestClassManager(IUnitTestProvider provider, TestRunFilter filter, ITestClass testClass, object instance)
	{
		return new TestClassManager(filter, _harness, testClass, instance, provider);
	}

	public TestMethodManager CreateTestMethodManager(IUnitTestProvider provider, ITestClass testClass, ITestMethod method, object instance)
	{
		return new TestMethodManager(_harness, testClass, method, instance, provider);
	}
}
