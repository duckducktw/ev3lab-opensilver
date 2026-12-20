using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.X3.LauncherShared;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
public class GetClipboardResponse : LauncherResponse
{
	public string ClipboardDataType { get; set; }

	public string ClipboardContents { get; set; }
}
