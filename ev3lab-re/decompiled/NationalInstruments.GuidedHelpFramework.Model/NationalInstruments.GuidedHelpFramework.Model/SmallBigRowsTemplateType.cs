using System.ComponentModel.Composition;

namespace NationalInstruments.GuidedHelpFramework.Model;

[PartCreationPolicy(CreationPolicy.Shared)]
[Export(typeof(ITemplateDataType))]
[ExportMetadata("UniqueID", "SmallBigRows")]
public sealed class SmallBigRowsTemplateType : TemplateDataType<SmallBigRowsTemplateData>
{
}
