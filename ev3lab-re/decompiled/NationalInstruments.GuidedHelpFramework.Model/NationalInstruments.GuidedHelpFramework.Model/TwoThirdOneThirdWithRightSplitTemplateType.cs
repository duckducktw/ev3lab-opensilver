using System.ComponentModel.Composition;

namespace NationalInstruments.GuidedHelpFramework.Model;

[Export(typeof(ITemplateDataType))]
[PartCreationPolicy(CreationPolicy.Shared)]
[ExportMetadata("UniqueID", "TwoThirdOneThirdWithRightSplit")]
public sealed class TwoThirdOneThirdWithRightSplitTemplateType : TemplateDataType<TwoThirdOneThirdWithRightSplitTemplateData>
{
}
