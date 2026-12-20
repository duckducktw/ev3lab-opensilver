using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace NationalInstruments.SourceModel.DataTypes;

public interface IParameterInfo
{
	ParameterAttributes Attributes { get; }

	object DefaultValue { get; }

	bool IsIn { get; }

	bool IsLcid { get; }

	bool IsOptional { get; }

	bool IsOut { get; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Retval", Justification = "TODO")]
	bool IsRetval { get; }

	IMemberInfo Member { get; }

	string Name { get; }

	IDataType ParameterType { get; }

	int Position { get; }

	object RawDefaultValue { get; }

	object[] GetCustomAttributes(bool inherit);

	object[] GetCustomAttributes(Type attributeType, bool inherit);

	IDataType[] GetOptionalCustomModifiers();

	IDataType[] GetRequiredCustomModifiers();

	bool IsDefined(Type attributeType, bool inherit);
}
