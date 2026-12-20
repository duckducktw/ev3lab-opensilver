using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Designer;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class SeekInfo
{
	internal string InsertInto { get; set; }

	internal PaletteElementsCollection Elements { get; set; }

	internal SeekInfo()
	{
	}
}
