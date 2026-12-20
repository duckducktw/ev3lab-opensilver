using System.ComponentModel.Composition;
using NationalInstruments.GuidedHelpFramework.Interfaces;

namespace NationalInstruments.GuidedHelpFramework.Model.SimpleData;

[PartCreationPolicy(CreationPolicy.Shared)]
[Export(typeof(ISimpleDataType))]
[ExportMetadata("UniqueID", "Video")]
public sealed class VideoSimpleDataType : SimpleDataType<VideoSimpleData>
{
}
