using System.Collections.Generic;
using System.Reflection;
using Microsoft.Silverlight.Testing.Harness;

namespace Microsoft.Silverlight.Testing.UnitTesting.Metadata;

public interface IAssembly
{
	MethodInfo AssemblyInitializeMethod { get; }

	MethodInfo AssemblyCleanupMethod { get; }

	IUnitTestProvider Provider { get; }

	string Name { get; }

	UnitTestHarness TestHarness { get; }

	ICollection<ITestClass> GetTestClasses();
}
