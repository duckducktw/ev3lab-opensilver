using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Composition;
using NationalInstruments.Composition.Localization.Restricted;
using NationalInstruments.SourceModel.Envoys;

namespace NationalInstruments.SourceModel.Storage;

[ExportMetadata("UniqueID", "{E5888B3E-341F-48F5-B979-051ABE86182D}")]
[Weight(1.0)]
[Name(typeof(ZipStorageType))]
[Export(typeof(IStorageType))]
[PartCreationPolicy(CreationPolicy.Shared)]
public class ZipStorageType : IStorageType
{
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	public const string UniqueID = "{E5888B3E-341F-48F5-B979-051ABE86182D}";

	[Import]
	public ICompositionHost Host { get; set; }

	public IStorageManager CreateStorageManager()
	{
		StorageManager storageManager = Host.CreateInstance<ZipStorageManager>();
		storageManager.StorageType = this;
		return storageManager;
	}
}
