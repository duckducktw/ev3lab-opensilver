using System.ComponentModel.Composition;
using NationalInstruments.GuidedHelpFramework.Interfaces;

namespace NationalInstruments.GuidedHelpFramework.Model.SimpleData;

[Export(typeof(ISimpleDataType))]
[PartCreationPolicy(CreationPolicy.Shared)]
[ExportMetadata("UniqueID", "Image")]
public sealed class ImageSimpleDataType : SimpleDataType<ImageSimpleData>
{
}
