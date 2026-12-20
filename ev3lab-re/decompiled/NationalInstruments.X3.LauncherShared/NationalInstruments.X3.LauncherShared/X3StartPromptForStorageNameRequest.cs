using System.Diagnostics.CodeAnalysis;
using NationalInstruments.X3.ClientInterfaces;

namespace NationalInstruments.X3.LauncherShared;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
public class X3StartPromptForStorageNameRequest : LauncherRequest
{
	public X3PromptForStorageNameOptions Options { get; set; }
}
