using System;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.X3.ClientInterfaces;

namespace NationalInstruments.X3.LauncherShared;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
public abstract class LauncherResponse : ClientResponse
{
	[SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays", Justification = "TODO")]
	public static Type[] AllClasses => new Type[16]
	{
		typeof(X3StartPromptForStorageNameResponse),
		typeof(GetClipboardResponse),
		typeof(OpenUrlResponse),
		typeof(OpenPdfResponse),
		typeof(ChangeResolutionResponse),
		typeof(AppFullyLoadedResponse),
		typeof(ReceiveServerMessagesOnConnectionResponse),
		typeof(AppShutdownResponse),
		typeof(DeliverInitialSilverlightSuppliedInfoResponse),
		typeof(BatchUpdateMenuItemResponse),
		typeof(DeliverWebServerLocalizedMappingsResponse),
		typeof(ShareProjectResponse),
		typeof(UpdateAllBlocksXmlResponse),
		typeof(MP3ToWavResponse),
		typeof(FindFontAndPushIntoDllResponse),
		typeof(SpecifyFontFileAndPushIntoDllResponse)
	};
}
