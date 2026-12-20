using System.ComponentModel.Composition;

namespace NationalInstruments.GuidedHelpFramework.Model;

[Export(typeof(ITemplateDataType))]
[ExportMetadata("UniqueID", "HalfColumns")]
[PartCreationPolicy(CreationPolicy.Shared)]
public sealed class HalfColumnsTemplateDataType : TemplateDataType<HalfColumnsTemplateData>
{
}
