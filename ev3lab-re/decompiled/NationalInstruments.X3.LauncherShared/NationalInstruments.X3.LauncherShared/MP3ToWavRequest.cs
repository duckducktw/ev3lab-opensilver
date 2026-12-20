using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.X3.LauncherShared;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
public class MP3ToWavRequest : LauncherRequest
{
	public string MP3FilePath { get; set; }
}
