using System;
using System.Reflection;

namespace NationalInstruments.SourceModel.DataTypes;

public interface IMemberInfo
{
	IDataType DeclaringType { get; }

	MemberTypes MemberType { get; }

	string MemberName { get; }

	IDataType ReflectedType { get; }

	object[] GetCustomAttributes(bool inherit);

	object[] GetCustomAttributes(Type attributeType, bool inherit);

	bool IsDefined(Type attributeType, bool inherit);
}
