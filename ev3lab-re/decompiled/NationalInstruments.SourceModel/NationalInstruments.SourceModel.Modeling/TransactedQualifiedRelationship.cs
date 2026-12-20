using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class TransactedQualifiedRelationship
{
	public TransactedObject<IQualifiedObject> TransactedTarget { get; private set; }

	public TransactedObject<IQualifiedDependency> TransactedSource { get; private set; }

	public TransactedQualifiedRelationship(TransactedObject<IQualifiedObject> target, TransactedObject<IQualifiedDependency> source)
	{
		TransactedTarget = target;
		TransactedSource = source;
	}
}
