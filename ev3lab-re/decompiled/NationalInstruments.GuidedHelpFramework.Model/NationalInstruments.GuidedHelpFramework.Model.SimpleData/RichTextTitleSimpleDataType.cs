using System.ComponentModel.Composition;
using NationalInstruments.GuidedHelpFramework.Interfaces;

namespace NationalInstruments.GuidedHelpFramework.Model.SimpleData;

[PartCreationPolicy(CreationPolicy.Shared)]
[Export(typeof(ISimpleDataType))]
[ExportMetadata("UniqueID", "RichTextTitle")]
public sealed class RichTextTitleSimpleDataType : SimpleDataType<RichTextTitleSimpleData>
{
}
