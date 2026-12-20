using System;
using System.Collections.Generic;
using System.Reflection;

namespace Microsoft.Silverlight.Testing.UnitTesting.Metadata;

public interface ITestClass
{
	Type Type { get; }

	bool Ignore { get; }

	MethodInfo TestInitializeMethod { get; }

	MethodInfo TestCleanupMethod { get; }

	MethodInfo ClassInitializeMethod { get; }

	MethodInfo ClassCleanupMethod { get; }

	string Name { get; }

	string Namespace { get; }

	IAssembly Assembly { get; }

	ICollection<ITestMethod> GetTestMethods();
}
