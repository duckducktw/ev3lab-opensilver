using System.ComponentModel.Composition;
using NationalInstruments.GuidedHelpFramework.Interfaces;

namespace NationalInstruments.GuidedHelpFramework.Model.SimpleData;

[ExportMetadata("UniqueID", "Sound")]
[PartCreationPolicy(CreationPolicy.Shared)]
[Export(typeof(ISimpleDataType))]
public sealed class SoundSimpleDataType : SimpleDataType<SoundSimpleData>
{
}
