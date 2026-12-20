using System.ComponentModel.Composition;

namespace NationalInstruments.GuidedHelpFramework.Model;

[Export(typeof(ITemplateDataType))]
[ExportMetadata("UniqueID", "Complex1")]
[PartCreationPolicy(CreationPolicy.Shared)]
public sealed class Complex1TemplateType : TemplateDataType<Complex1TemplateData>
{
}
