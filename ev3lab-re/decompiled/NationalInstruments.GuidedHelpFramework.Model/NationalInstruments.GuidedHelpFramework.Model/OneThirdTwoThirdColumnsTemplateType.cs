using System.ComponentModel.Composition;

namespace NationalInstruments.GuidedHelpFramework.Model;

[PartCreationPolicy(CreationPolicy.Shared)]
[Export(typeof(ITemplateDataType))]
[ExportMetadata("UniqueID", "OneThirdTwoThirdColumns")]
public sealed class OneThirdTwoThirdColumnsTemplateType : TemplateDataType<OneThirdTwoThirdColumnsTemplateData>
{
}
