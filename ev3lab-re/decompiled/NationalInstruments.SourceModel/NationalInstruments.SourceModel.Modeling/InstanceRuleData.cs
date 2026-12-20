using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class InstanceRuleData
{
	public InstanceRule Rule { get; set; }

	public Element RegisteringElement { get; set; }

	public Element TargetElement { get; set; }

	public TransactionResultStatus Status { get; set; }

	public TransactionItem TransactionItem { get; set; }
}
