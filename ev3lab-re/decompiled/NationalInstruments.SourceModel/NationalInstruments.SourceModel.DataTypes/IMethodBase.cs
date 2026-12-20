using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace NationalInstruments.SourceModel.DataTypes;

public interface IMethodBase : IMemberInfo
{
	MethodAttributes Attributes { get; }

	CallingConventions CallingConvention { get; }

	MethodBase CompiledMethod { get; }

	bool ContainsGenericParameters { get; }

	bool IsAbstract { get; }

	bool IsAssembly { get; }

	bool IsCompiled { get; }

	bool IsConstructor { get; }

	bool IsFamily { get; }

	bool IsFamilyAndAssembly { get; }

	bool IsFamilyOrAssembly { get; }

	bool IsFinal { get; }

	bool IsGenericMethod { get; }

	bool IsGenericMethodDefinition { get; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sig", Justification = "TODO")]
	bool IsHideBySig { get; }

	bool IsPrivate { get; }

	bool IsPublic { get; }

	bool IsSpecialName { get; }

	bool IsStatic { get; }

	bool IsVirtual { get; }

	bool IsVirtualInstrument { get; }

	IDataType[] GetGenericArguments();

	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Flags", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	MethodImplAttributes GetMethodImplementationFlags();

	IParameterInfo[] GetParameters();
}
