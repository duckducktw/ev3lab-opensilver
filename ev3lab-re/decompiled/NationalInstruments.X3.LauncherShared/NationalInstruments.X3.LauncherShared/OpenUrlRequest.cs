using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.X3.LauncherShared;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
public class OpenUrlRequest : LauncherRequest
{
	[SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings", Justification = "No.")]
	public string UrlString { get; set; }
}
