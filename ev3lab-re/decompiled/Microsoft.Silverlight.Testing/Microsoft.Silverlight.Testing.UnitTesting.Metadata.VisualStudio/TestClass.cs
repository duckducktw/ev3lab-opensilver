using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Silverlight.Testing.Harness;

namespace Microsoft.Silverlight.Testing.UnitTesting.Metadata.VisualStudio;

public class TestClass : ITestClass
{
	internal enum Methods
	{
		ClassInitialize,
		ClassCleanup,
		TestInitialize,
		TestCleanup
	}

	private Type _type;

	private ICollection<ITestMethod> _tests;

	private bool _testsLoaded;

	private IDictionary<Methods, LazyMethodInfo> _m;

	public IAssembly Assembly { get; protected set; }

	public Type Type => _type;

	public string Name => _type.Name;

	public string Namespace => _type.Namespace;

	public bool Ignore => ReflectionUtility.HasAttribute(_type, ProviderAttributes.IgnoreAttribute);

	public MethodInfo TestInitializeMethod
	{
		get
		{
			if (_m[Methods.TestInitialize] != null)
			{
				return _m[Methods.TestInitialize].GetMethodInfo();
			}
			return null;
		}
	}

	public MethodInfo TestCleanupMethod
	{
		get
		{
			if (_m[Methods.TestCleanup] != null)
			{
				return _m[Methods.TestCleanup].GetMethodInfo();
			}
			return null;
		}
	}

	public MethodInfo ClassInitializeMethod
	{
		get
		{
			if (_m[Methods.ClassInitialize] != null)
			{
				return _m[Methods.ClassInitialize].GetMethodInfo();
			}
			return null;
		}
	}

	public MethodInfo ClassCleanupMethod
	{
		get
		{
			if (_m[Methods.ClassCleanup] != null)
			{
				return _m[Methods.ClassCleanup].GetMethodInfo();
			}
			return null;
		}
	}

	private TestClass(IAssembly assembly)
	{
		_tests = new List<ITestMethod>();
		_m = new Dictionary<Methods, LazyMethodInfo>(4);
		_m[Methods.ClassCleanup] = null;
		_m[Methods.ClassInitialize] = null;
		_m[Methods.TestCleanup] = null;
		_m[Methods.TestInitialize] = null;
		Assembly = assembly;
	}

	public TestClass(IAssembly assembly, Type testClassType)
		: this(assembly)
	{
		_type = testClassType;
		if ((object)_type == null)
		{
			throw new ArgumentNullException("testClassType");
		}
		_m[Methods.ClassCleanup] = new LazyMethodInfo(_type, ProviderAttributes.ClassCleanup);
		_m[Methods.ClassInitialize] = new LazyMethodInfo(_type, ProviderAttributes.ClassInitialize);
		_m[Methods.TestCleanup] = new LazyMethodInfo(_type, ProviderAttributes.TestCleanup);
		_m[Methods.TestInitialize] = new LazyMethodInfo(_type, ProviderAttributes.TestInitialize);
	}

	public ICollection<ITestMethod> GetTestMethods()
	{
		if (!_testsLoaded)
		{
			ICollection<MethodInfo> methodsWithAttribute = ReflectionUtility.GetMethodsWithAttribute(_type, ProviderAttributes.TestMethod);
			_tests = new List<ITestMethod>(methodsWithAttribute.Count);
			foreach (MethodInfo item in methodsWithAttribute)
			{
				_tests.Add(new TestMethod(item));
			}
			_testsLoaded = true;
		}
		return _tests;
	}

	public override string ToString()
	{
		return Name;
	}
}
