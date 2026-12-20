using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Silverlight.Testing.Harness;
using Microsoft.Silverlight.Testing.UnitTesting.Metadata.VisualStudio;

namespace Microsoft.Silverlight.Testing.UnitTesting.Metadata;

public static class UnitTestProviders
{
	private static List<IUnitTestProvider> _providers;

	public static IList<IUnitTestProvider> Providers => _providers;

	static UnitTestProviders()
	{
		_providers = new List<IUnitTestProvider>();
		_providers.Add(new VsttProvider());
	}

	public static IUnitTestProvider GetAssemblyProvider(UnitTestHarness harness, Assembly testAssembly)
	{
		List<IAssembly> list = new List<IAssembly>();
		foreach (IUnitTestProvider provider in _providers)
		{
			IAssembly unitTestAssembly = provider.GetUnitTestAssembly(harness, testAssembly);
			ICollection<ITestClass> testClasses = unitTestAssembly.GetTestClasses();
			if (testClasses.Count > 0)
			{
				list.Add(unitTestAssembly);
			}
		}
		if (list.Count > 1)
		{
			throw new InvalidOperationException();
		}
		using (List<IAssembly>.Enumerator enumerator2 = list.GetEnumerator())
		{
			if (enumerator2.MoveNext())
			{
				IAssembly current2 = enumerator2.Current;
				return current2.Provider;
			}
		}
		return null;
	}

	public static IAssembly GetAssemblyWrapper(UnitTestHarness harness, Assembly testAssembly)
	{
		return GetAssemblyProvider(harness, testAssembly)?.GetUnitTestAssembly(harness, testAssembly);
	}
}
