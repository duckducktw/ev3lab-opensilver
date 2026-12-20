using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.X3.LauncherShared;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
public class ChangeResolutionRequest : LauncherRequest
{
	public double Width { get; set; }

	public double Height { get; set; }
}
