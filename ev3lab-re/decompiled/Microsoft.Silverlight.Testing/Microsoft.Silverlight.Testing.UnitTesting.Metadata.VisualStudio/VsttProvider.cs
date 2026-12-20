using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Silverlight.Testing.Harness;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Microsoft.Silverlight.Testing.UnitTesting.Metadata.VisualStudio;

public class VsttProvider : IUnitTestProvider
{
	private const string ProviderName = "VSTT";

	private const UnitTestProviderCapabilities MyCapabilities = UnitTestProviderCapabilities.AssemblySupportsInitializeMethod | UnitTestProviderCapabilities.AssemblySupportsCleanupMethod | UnitTestProviderCapabilities.ClassCanIgnore | UnitTestProviderCapabilities.MethodCanIgnore | UnitTestProviderCapabilities.MethodCanDescribe;

	private Dictionary<Assembly, IAssembly> _assemblyCache;

	public string Name => "VSTT";

	public UnitTestProviderCapabilities Capabilities => UnitTestProviderCapabilities.AssemblySupportsInitializeMethod | UnitTestProviderCapabilities.AssemblySupportsCleanupMethod | UnitTestProviderCapabilities.ClassCanIgnore | UnitTestProviderCapabilities.MethodCanIgnore | UnitTestProviderCapabilities.MethodCanDescribe;

	public bool HasCapability(UnitTestProviderCapabilities capability)
	{
		return (capability & (UnitTestProviderCapabilities.AssemblySupportsInitializeMethod | UnitTestProviderCapabilities.AssemblySupportsCleanupMethod | UnitTestProviderCapabilities.ClassCanIgnore | UnitTestProviderCapabilities.MethodCanIgnore | UnitTestProviderCapabilities.MethodCanDescribe)) == capability;
	}

	public VsttProvider()
	{
		_assemblyCache = new Dictionary<Assembly, IAssembly>(2);
	}

	public IAssembly GetUnitTestAssembly(UnitTestHarness testHarness, Assembly assemblyReference)
	{
		if (_assemblyCache.ContainsKey(assemblyReference))
		{
			return _assemblyCache[assemblyReference];
		}
		_assemblyCache[assemblyReference] = new UnitTestFrameworkAssembly(this, testHarness, assemblyReference);
		return _assemblyCache[assemblyReference];
	}

	public bool IsFailedAssert(Exception exception)
	{
		Type type = exception.GetType();
		Type typeFromHandle = typeof(AssertFailedException);
		if ((object)type != typeFromHandle)
		{
			return type.IsSubclassOf(typeFromHandle);
		}
		return true;
	}
}
