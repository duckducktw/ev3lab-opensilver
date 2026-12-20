using System.ComponentModel.Composition;

namespace NationalInstruments.GuidedHelpFramework.Model;

[Export(typeof(ITemplateDataType))]
[PartCreationPolicy(CreationPolicy.Shared)]
[ExportMetadata("UniqueID", "BigSmallRows")]
public sealed class BigSmallRowsTemplateType : TemplateDataType<BigSmallRowsTemplateData>
{
}
