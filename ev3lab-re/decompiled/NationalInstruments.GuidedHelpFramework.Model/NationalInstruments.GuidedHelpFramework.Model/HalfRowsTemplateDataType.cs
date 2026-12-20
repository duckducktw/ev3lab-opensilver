using System.ComponentModel.Composition;

namespace NationalInstruments.GuidedHelpFramework.Model;

[Export(typeof(ITemplateDataType))]
[PartCreationPolicy(CreationPolicy.Shared)]
[ExportMetadata("UniqueID", "HalfRows")]
public sealed class HalfRowsTemplateDataType : TemplateDataType<HalfRowsTemplateData>
{
}
