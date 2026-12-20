using System.ComponentModel.Composition;

namespace NationalInstruments.GuidedHelpFramework.Model;

[PartCreationPolicy(CreationPolicy.Shared)]
[Export(typeof(ITemplateDataType))]
[ExportMetadata("UniqueID", "OneThirdTwoThirdWithRightSplit")]
public sealed class OneThirdTwoThirdWithRightSplitTemplateType : TemplateDataType<OneThirdTwoThirdWithRightSplitTemplateData>
{
}
