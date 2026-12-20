using System;
using System.Collections.Generic;
using System.Reflection;

namespace Microsoft.Silverlight.Testing.UnitTesting.Metadata;

public interface ITestMethod
{
	MethodInfo Method { get; }

	bool Ignore { get; }

	string Description { get; }

	string Name { get; }

	string Category { get; }

	string Owner { get; }

	IExpectedException ExpectedException { get; }

	int? Timeout { get; }

	ICollection<ITestProperty> Properties { get; }

	ICollection<IWorkItemMetadata> WorkItems { get; }

	IPriority Priority { get; }

	event EventHandler<StringEventArgs> WriteLine;

	void DecorateInstance(object instance);

	IEnumerable<Attribute> GetDynamicAttributes();

	void Invoke(object instance);
}
