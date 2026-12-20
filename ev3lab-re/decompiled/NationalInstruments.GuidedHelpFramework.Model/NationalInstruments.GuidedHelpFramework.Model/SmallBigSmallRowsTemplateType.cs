using System.ComponentModel.Composition;

namespace NationalInstruments.GuidedHelpFramework.Model;

[PartCreationPolicy(CreationPolicy.Shared)]
[Export(typeof(ITemplateDataType))]
[ExportMetadata("UniqueID", "SmallBigSmallRows")]
public sealed class SmallBigSmallRowsTemplateType : TemplateDataType<SmallBigSmallRowsTemplateData>
{
}
