using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal sealed class DataItemDefaultValueInfo
{
	public DataItemDefaultValueFormat Format { get; set; }

	public string ValueString { get; set; }
}
