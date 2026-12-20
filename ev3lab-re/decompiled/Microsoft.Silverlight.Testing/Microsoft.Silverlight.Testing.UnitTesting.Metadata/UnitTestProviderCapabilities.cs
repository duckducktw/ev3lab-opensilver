using System;

namespace Microsoft.Silverlight.Testing.UnitTesting.Metadata;

[Flags]
public enum UnitTestProviderCapabilities
{
	None = 0,
	AssemblySupportsInitializeMethod = 1,
	AssemblySupportsCleanupMethod = 2,
	ClassCanIgnore = 4,
	MethodCanIgnore = 8,
	MethodCanDescribe = 0x10,
	MethodCanCategorize = 0x20,
	MethodCanHaveOwner = 0x40,
	MethodCanHavePriority = 0x80,
	MethodCanHaveProperties = 0x100,
	MethodCanHaveTimeout = 0x200,
	MethodCanHaveWorkItems = 0x400
}
