using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
public enum WiringTransaction
{
	StartWiring,
	InitialStubWire,
	ExtendWire,
	AutoWiring,
	DisconnectSelection,
	RemoveWires,
	TackWire,
	ForceShapingAlways
}
