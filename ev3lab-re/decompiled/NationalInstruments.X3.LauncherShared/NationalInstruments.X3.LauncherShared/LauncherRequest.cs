using System;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.X3.ClientInterfaces;

namespace NationalInstruments.X3.LauncherShared;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
public abstract class LauncherRequest : ClientRequest
{
	[SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays", Justification = "TODO")]
	public static Type[] AllClasses => new Type[16]
	{
		typeof(X3StartPromptForStorageNameRequest),
		typeof(GetClipboardRequest),
		typeof(OpenUrlRequest),
		typeof(OpenPdfRequest),
		typeof(ChangeResolutionRequest),
		typeof(AppFullyLoadedRequest),
		typeof(ReceiveServerMessagesOnConnectionRequest),
		typeof(AppShutdownRequest),
		typeof(DeliverInitialSilverlightSuppliedInfoRequest),
		typeof(BatchUpdateMenuItemRequest),
		typeof(DeliverWebServerLocalizedMappingsRequest),
		typeof(ShareProjectRequest),
		typeof(UpdateAllBlocksXmlRequest),
		typeof(MP3ToWavRequest),
		typeof(FindFontAndPushIntoDllRequest),
		typeof(SpecifyFontFileAndPushIntoDllRequest)
	};
}
