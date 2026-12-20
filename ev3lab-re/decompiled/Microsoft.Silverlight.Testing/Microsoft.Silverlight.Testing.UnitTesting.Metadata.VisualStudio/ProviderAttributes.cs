using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Microsoft.Silverlight.Testing.UnitTesting.Metadata.VisualStudio;

internal static class ProviderAttributes
{
	public static Type TestClass { get; private set; }

	public static Type IgnoreAttribute { get; private set; }

	public static Type ClassInitialize { get; private set; }

	public static Type Priority { get; private set; }

	public static Type ClassCleanup { get; private set; }

	public static Type TestInitialize { get; private set; }

	public static Type TestCleanup { get; private set; }

	public static Type DescriptionAttribute { get; private set; }

	public static Type TimeoutAttribute { get; private set; }

	public static Type OwnerAttribute { get; private set; }

	public static Type ExpectedExceptionAttribute { get; private set; }

	public static Type AssemblyInitialize { get; private set; }

	public static Type AssemblyCleanup { get; private set; }

	public static Type TestMethod { get; private set; }

	public static Type TestProperty { get; private set; }

	static ProviderAttributes()
	{
		TestClass = typeof(TestClassAttribute);
		IgnoreAttribute = typeof(IgnoreAttribute);
		ClassInitialize = typeof(ClassInitializeAttribute);
		ClassCleanup = typeof(ClassCleanupAttribute);
		TestInitialize = typeof(TestInitializeAttribute);
		TestCleanup = typeof(TestCleanupAttribute);
		DescriptionAttribute = typeof(DescriptionAttribute);
		TimeoutAttribute = typeof(TimeoutAttribute);
		OwnerAttribute = typeof(OwnerAttribute);
		ExpectedExceptionAttribute = typeof(ExpectedExceptionAttribute);
		AssemblyInitialize = typeof(AssemblyInitializeAttribute);
		AssemblyCleanup = typeof(AssemblyCleanupAttribute);
		TestMethod = typeof(TestMethodAttribute);
		Priority = typeof(PriorityAttribute);
		TestProperty = typeof(TestPropertyAttribute);
	}
}
