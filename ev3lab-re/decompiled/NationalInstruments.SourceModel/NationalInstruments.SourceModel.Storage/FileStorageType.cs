using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Composition;
using NationalInstruments.Composition.Localization.Restricted;
using NationalInstruments.SourceModel.Envoys;

namespace NationalInstruments.SourceModel.Storage;

[PartCreationPolicy(CreationPolicy.Shared)]
[Weight(0.1)]
[ExportMetadata("LargeImage", "Resources/FileStorage_32x32.png")]
[Export(typeof(IStorageType))]
[ExportMetadata("UniqueID", "{D0DB184B-DE37-4616-8C10-8FCB5D0F5665}")]
[Name(typeof(FileStorageType))]
[ExportMetadata("SmallImage", "Resources/FileStorage_16x16.png")]
public class FileStorageType : IStorageType
{
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	public const string UniqueID = "{D0DB184B-DE37-4616-8C10-8FCB5D0F5665}";

	[Import]
	public ICompositionHost Host { get; set; }

	public IStorageManager CreateStorageManager()
	{
		StorageManager storageManager = Host.CreateInstance<FileStorageManager>();
		storageManager.StorageType = this;
		return storageManager;
	}
}
