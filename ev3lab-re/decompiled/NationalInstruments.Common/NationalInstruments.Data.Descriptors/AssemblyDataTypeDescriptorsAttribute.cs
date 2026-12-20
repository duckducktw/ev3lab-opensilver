using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Descriptors;

[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = false, Inherited = false)]
public sealed class AssemblyDataTypeDescriptorsAttribute : Attribute
{
	private readonly ReadOnlyCollection<Type> _descriptorTypes;

	public ReadOnlyCollection<Type> DescriptorTypes => _descriptorTypes;

	public AssemblyDataTypeDescriptorsAttribute(params Type[] implementedDescriptorTypes)
	{
		_descriptorTypes = ((implementedDescriptorTypes != null) ? ((IEnumerable<Type>)implementedDescriptorTypes) : Enumerable.Empty<Type>()).ToArray().ToReadOnlyCollection();
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public AssemblyDataTypeDescriptorsAttribute(Type implementedDescriptorType)
		: this(new Type[1] { implementedDescriptorType })
	{
	}
}
