using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.WireRouting.HighTowerRouting;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
public enum LineListType
{
	InvalidDirection = -1,
	SourceHorizontal,
	SourceVertical,
	DestinationHorizontal,
	DestinationVertical
}
