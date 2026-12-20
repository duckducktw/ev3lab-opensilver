using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace NationalInstruments.SourceModel.DataTypes;

public interface IEventInfo : IMemberInfo
{
	EventAttributes Attributes { get; }

	EventInfo CompiledEvent { get; }

	IDataType EventHandlerType { get; }

	bool IsCompiled { get; }

	bool IsMulticast { get; }

	bool IsSpecialName { get; }

	IMethodInfo GetAddMethod();

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "nonPublic", Justification = "TODO")]
	IMethodInfo GetAddMethod(bool nonPublic);

	IMethodInfo GetRaiseMethod();

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "nonPublic", Justification = "TODO")]
	IMethodInfo GetRaiseMethod(bool nonPublic);

	IMethodInfo GetRemoveMethod();

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "nonPublic", Justification = "TODO")]
	IMethodInfo GetRemoveMethod(bool nonPublic);
}
