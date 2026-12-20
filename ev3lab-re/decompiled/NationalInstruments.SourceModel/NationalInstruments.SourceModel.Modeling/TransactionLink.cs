using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class TransactionLink
{
	public LinkDirection LinkDirection { get; set; }

	public Transaction NestedTransaction { get; set; }

	public Transaction OutermostParentTransaction { get; set; }

	public bool ShouldExecuteActionFromParent { get; set; }
}
