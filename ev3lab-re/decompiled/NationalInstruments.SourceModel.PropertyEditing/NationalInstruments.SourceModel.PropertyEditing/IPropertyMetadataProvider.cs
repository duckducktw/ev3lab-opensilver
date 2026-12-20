using System;
using System.Reflection;

namespace NationalInstruments.SourceModel.PropertyEditing;

public interface IPropertyMetadataProvider
{
	Attribute GetCustomAttribute(Type owningType, MemberInfo element, Type attributeType);

	Attribute[] GetCustomAttributes(Type owningType, MemberInfo element, Type attributeType);
}
