using System;
using System.Reflection;
using Microsoft.Silverlight.Testing.Harness;

namespace Microsoft.Silverlight.Testing.UnitTesting.Metadata;

public interface IUnitTestProvider
{
	string Name { get; }

	UnitTestProviderCapabilities Capabilities { get; }

	IAssembly GetUnitTestAssembly(UnitTestHarness testHarness, Assembly assemblyReference);

	bool HasCapability(UnitTestProviderCapabilities capability);

	bool IsFailedAssert(Exception exception);
}
