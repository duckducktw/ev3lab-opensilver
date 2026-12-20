using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.PropertyEditing.Design;

[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes", Justification = "TODO")]
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
[MetadataAttribute]
public class SupportedPropertyTypeAttribute : Attribute
{
	private Type _supportedPropertyType;

	public Type SupportedPropertyType => _supportedPropertyType;

	public SupportedPropertyTypeAttribute(Type supportedPropertyType)
	{
		_supportedPropertyType = supportedPropertyType;
	}
}
