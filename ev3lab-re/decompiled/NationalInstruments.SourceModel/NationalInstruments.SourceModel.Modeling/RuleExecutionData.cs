using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class RuleExecutionData
{
	public TransactionItem Transaction { get; set; }

	public Dictionary<ModelBatchRule, int> RuleAndCookie { get; set; }

	public TransactionItem OriginalTransaction { get; set; }
}
