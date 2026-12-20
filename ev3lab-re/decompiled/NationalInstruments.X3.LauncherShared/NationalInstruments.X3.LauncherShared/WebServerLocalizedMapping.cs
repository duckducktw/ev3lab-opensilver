using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.X3.LauncherShared;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
public class WebServerLocalizedMapping
{
	public string WebServerRoot { get; set; }

	public string LocalRoot { get; set; }
}
