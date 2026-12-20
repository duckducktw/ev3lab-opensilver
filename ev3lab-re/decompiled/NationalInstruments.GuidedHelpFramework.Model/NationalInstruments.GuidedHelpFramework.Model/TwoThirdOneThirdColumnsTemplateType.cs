using System.ComponentModel.Composition;

namespace NationalInstruments.GuidedHelpFramework.Model;

[ExportMetadata("UniqueID", "TwoThirdOneThirdColumns")]
[PartCreationPolicy(CreationPolicy.Shared)]
[Export(typeof(ITemplateDataType))]
public sealed class TwoThirdOneThirdColumnsTemplateType : TemplateDataType<TwoThirdOneThirdColumnsTemplateData>
{
}
