using System;

namespace NationalInstruments.Data.Descriptors;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = false, Inherited = false)]
public sealed class DataTypeDescriptorAttribute : Attribute
{
	private readonly Type _descriptorType;

	public Type DescriptorType => _descriptorType;

	public DataTypeDescriptorAttribute(Type descriptorType)
	{
		_descriptorType = descriptorType;
	}
}
