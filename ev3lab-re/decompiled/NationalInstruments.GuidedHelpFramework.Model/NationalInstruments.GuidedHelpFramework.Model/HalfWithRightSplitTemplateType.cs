using System.ComponentModel.Composition;

namespace NationalInstruments.GuidedHelpFramework.Model;

[Export(typeof(ITemplateDataType))]
[PartCreationPolicy(CreationPolicy.Shared)]
[ExportMetadata("UniqueID", "HalfWithRightSplit")]
public sealed class HalfWithRightSplitTemplateType : TemplateDataType<HalfWithRightSplitTemplateData>
{
}
