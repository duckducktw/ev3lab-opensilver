using System.ComponentModel.Composition;

namespace NationalInstruments.GuidedHelpFramework.Model;

[Export(typeof(ITemplateDataType))]
[ExportMetadata("UniqueID", "Full")]
[PartCreationPolicy(CreationPolicy.Shared)]
public sealed class FullTemplateDataType : TemplateDataType<FullTemplateData>
{
}
