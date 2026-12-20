using System.ComponentModel.Composition;

namespace NationalInstruments.GuidedHelpFramework.Model;

[Export(typeof(ITemplateDataType))]
[PartCreationPolicy(CreationPolicy.Shared)]
[ExportMetadata("UniqueID", "SmallBigSmallRowsWithSplitMiddle")]
public sealed class SmallBigSmallRowsWithSplitMiddleTemplateType : TemplateDataType<SmallBigSmallRowsWithSplitMiddleTemplateData>
{
}
