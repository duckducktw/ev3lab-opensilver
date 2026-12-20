using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Silverlight.Testing.Harness;

namespace Microsoft.Silverlight.Testing.UnitTesting.Metadata.VisualStudio;

public class UnitTestFrameworkAssembly : IAssembly
{
	private Assembly _assembly;

	private LazyMethodInfo _init;

	private LazyMethodInfo _cleanup;

	private IUnitTestProvider _provider;

	private UnitTestHarness _harness;

	public string Name
	{
		get
		{
			string text = _assembly.ToString();
			if (!text.Contains(", "))
			{
				return text;
			}
			return text.Substring(0, text.IndexOf(",", StringComparison.Ordinal));
		}
	}

	public IUnitTestProvider Provider => _provider;

	public MethodInfo AssemblyInitializeMethod => _init.GetMethodInfo();

	public MethodInfo AssemblyCleanupMethod => _cleanup.GetMethodInfo();

	public UnitTestHarness TestHarness => _harness;

	public UnitTestHarness UnitTestHarness => _harness;

	public UnitTestFrameworkAssembly(IUnitTestProvider provider, UnitTestHarness unitTestHarness, Assembly assembly)
	{
		_provider = provider;
		_harness = unitTestHarness;
		_assembly = assembly;
		_init = new LazyAssemblyMethodInfo(_assembly, ProviderAttributes.AssemblyInitialize);
		_cleanup = new LazyAssemblyMethodInfo(_assembly, ProviderAttributes.AssemblyCleanup);
	}

	public ICollection<ITestClass> GetTestClasses()
	{
		ICollection<Type> typesWithAttribute = ReflectionUtility.GetTypesWithAttribute(_assembly, ProviderAttributes.TestClass);
		List<ITestClass> list = new List<ITestClass>(typesWithAttribute.Count);
		foreach (Type item in typesWithAttribute)
		{
			list.Add(new TestClass(this, item));
		}
		return list;
	}
}
