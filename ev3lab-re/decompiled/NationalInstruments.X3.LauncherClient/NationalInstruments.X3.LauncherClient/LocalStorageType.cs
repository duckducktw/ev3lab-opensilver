using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Storage;

namespace NationalInstruments.X3.LauncherClient;

[PartCreationPolicy(CreationPolicy.Shared)]
[ExportMetadata("UniqueID", "{618EB4AF-0278-4CC9-ACFF-0A7390BD24EB}")]
[ExportMetadata("Name", "Local File Storage")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
[Export(typeof(IStorageType))]
[ExportMetadata("SmallImage", "Resources/NiWebStorage_16x16.png")]
[ExportMetadata("LargeImage", "Resources/NiWebStorage_32x32.png")]
[Weight(0.0)]
public class LocalStorageType : IStorageType
{
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	public const string UniqueID = "{618EB4AF-0278-4CC9-ACFF-0A7390BD24EB}";

	[Import]
	public ICompositionHost Host { get; set; }

	public IStorageManager CreateStorageManager()
	{
		StorageManager storageManager = Host.CreateInstance<LocalStorageManager>();
		storageManager.StorageType = this;
		return storageManager;
	}
}
