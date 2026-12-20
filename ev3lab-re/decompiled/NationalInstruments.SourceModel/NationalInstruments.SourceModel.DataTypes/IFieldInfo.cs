using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace NationalInstruments.SourceModel.DataTypes;

public interface IFieldInfo : IMemberInfo
{
	FieldAttributes Attributes { get; }

	FieldInfo CompiledField { get; }

	IDataType FieldType { get; }

	bool IsAssembly { get; }

	bool IsCompiled { get; }

	bool IsFamily { get; }

	bool IsFamilyAndAssembly { get; }

	bool IsFamilyOrAssembly { get; }

	bool IsInitOnly { get; }

	bool IsLiteral { get; }

	bool IsNotSerialized { get; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Pinvoke", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1711:IdentifiersShouldNotHaveIncorrectSuffix", Justification = "Microsoftdiditfirst")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Impl", Justification = "TODO")]
	bool IsPinvokeImpl { get; }

	bool IsPrivate { get; }

	bool IsPublic { get; }

	bool IsSpecialName { get; }

	bool IsStatic { get; }

	IDataType[] GetOptionalCustomModifiers();

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	object GetRawConstantValue();

	IDataType[] GetRequiredCustomModifiers();
}
