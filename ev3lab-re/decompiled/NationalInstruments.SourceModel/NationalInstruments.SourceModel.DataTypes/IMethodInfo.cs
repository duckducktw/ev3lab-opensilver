using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace NationalInstruments.SourceModel.DataTypes;

public interface IMethodInfo : IMethodBase, IMemberInfo
{
	IParameterInfo ReturnParameter { get; }

	IDataType ReturnType { get; }

	ICustomAttributeProvider ReturnTypeCustomAttributes { get; }

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	IMethodInfo GetBaseDefinition();

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	IMethodInfo GetGenericMethodDefinition();

	IMethodInfo MakeGenericMethod(params IDataType[] typeArguments);
}
