using System.ComponentModel.Composition;
using NationalInstruments.GuidedHelpFramework.Interfaces;

namespace NationalInstruments.GuidedHelpFramework.Model.SimpleData;

[Export(typeof(ISimpleDataType))]
[PartCreationPolicy(CreationPolicy.Shared)]
[ExportMetadata("UniqueID", "Media")]
public sealed class MediaSimpleDataType : SimpleDataType<MediaSimpleData>
{
}
