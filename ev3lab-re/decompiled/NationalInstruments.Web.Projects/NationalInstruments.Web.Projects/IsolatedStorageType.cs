using System.ComponentModel.Composition;
using NationalInstruments.Composition;
using NationalInstruments.Composition.Localization.Restricted;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Storage;

namespace NationalInstruments.Web.Projects;

[Export(typeof(IStorageType))]
[Weight(0.3)]
[ExportMetadata("UniqueID", "{7A3B8D2F-BF21-46E8-A9F4-41C38C3474B9}")]
[Name(typeof(IsolatedStorageType))]
[PartCreationPolicy(CreationPolicy.Shared)]
[ExportMetadata("SmallImage", "Resources/FileStorage_16x16.png")]
[ExportMetadata("LargeImage", "Resources/FileStorage_32x32.png")]
public class IsolatedStorageType : IStorageType
{
	[Import]
	public ICompositionHost Host { get; set; }

	public IStorageManager CreateStorageManager()
	{
		StorageManager storageManager = Host.CreateInstance<IsolatedStorageManager>();
		storageManager.StorageType = this;
		return storageManager;
	}
}
