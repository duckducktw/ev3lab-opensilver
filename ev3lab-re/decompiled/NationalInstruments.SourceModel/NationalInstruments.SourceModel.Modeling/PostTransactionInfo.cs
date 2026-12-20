using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class PostTransactionInfo
{
	internal object RegisteringObject { get; set; }

	internal PostTransactionExecutor Delegate { get; set; }

	internal bool MatchesOther(PostTransactionInfo other)
	{
		if (other.RegisteringObject == RegisteringObject && other.Delegate == Delegate)
		{
			return true;
		}
		return false;
	}
}
