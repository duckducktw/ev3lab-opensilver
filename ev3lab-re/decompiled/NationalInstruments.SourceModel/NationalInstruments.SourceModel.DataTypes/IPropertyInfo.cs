using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace NationalInstruments.SourceModel.DataTypes;

public interface IPropertyInfo : IMemberInfo
{
	PropertyAttributes Attributes { get; }

	PropertyInfo CompiledProperty { get; }

	bool CanRead { get; }

	bool CanWrite { get; }

	bool IsCompiled { get; }

	bool IsSpecialName { get; }

	IDataType PropertyType { get; }

	IMethodInfo[] GetAccessors();

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "nonPublic", Justification = "TODO")]
	IMethodInfo[] GetAccessors(bool nonPublic);

	IMethodInfo GetGetMethod();

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "nonPublic", Justification = "TODO")]
	IMethodInfo GetGetMethod(bool nonPublic);

	IParameterInfo[] GetIndexParameters();

	IMethodInfo GetSetMethod();

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "nonPublic", Justification = "TODO")]
	IMethodInfo GetSetMethod(bool nonPublic);
}
