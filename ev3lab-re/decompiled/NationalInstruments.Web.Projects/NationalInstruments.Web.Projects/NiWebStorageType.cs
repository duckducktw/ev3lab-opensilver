using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Composition;
using NationalInstruments.Composition.Localization.Restricted;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Storage;

namespace NationalInstruments.Web.Projects;

[ExportMetadata("SmallImage", "Resources/NiWebStorage_16x16.png")]
[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Ni", Justification = "TODO")]
[PartCreationPolicy(CreationPolicy.Shared)]
[ExportMetadata("UniqueID", "{4C3BB88A-4DF2-46EA-AFF4-A2070281AA03}")]
[Name(typeof(NiWebStorageType))]
[ExportMetadata("LargeImage", "Resources/NiWebStorage_32x32.png")]
[Export(typeof(IStorageType))]
[Weight(0.2)]
public class NiWebStorageType : IStorageType
{
	[Import]
	public ICompositionHost Host { get; set; }

	public IStorageManager CreateStorageManager()
	{
		StorageManager storageManager = Host.CreateInstance<NiWebStorageManager>();
		storageManager.StorageType = this;
		return storageManager;
	}
}
