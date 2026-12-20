using System.ComponentModel.Composition;
using NationalInstruments.GuidedHelpFramework.Interfaces;

namespace NationalInstruments.GuidedHelpFramework.Model.SimpleData;

[PartCreationPolicy(CreationPolicy.Shared)]
[Export(typeof(ISimpleDataType))]
[ExportMetadata("UniqueID", "RichText")]
public sealed class RichTextSimpleDataType : SimpleDataType<RichTextSimpleData>
{
}
