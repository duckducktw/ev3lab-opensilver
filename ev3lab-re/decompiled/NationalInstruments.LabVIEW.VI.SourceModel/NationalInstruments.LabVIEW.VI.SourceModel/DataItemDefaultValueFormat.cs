using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal enum DataItemDefaultValueFormat
{
	Inline,
	NestedXaml
}
