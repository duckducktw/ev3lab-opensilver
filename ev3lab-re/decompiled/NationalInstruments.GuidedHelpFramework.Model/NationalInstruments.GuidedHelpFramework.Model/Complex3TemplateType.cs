using System.ComponentModel.Composition;

namespace NationalInstruments.GuidedHelpFramework.Model;

[PartCreationPolicy(CreationPolicy.Shared)]
[ExportMetadata("UniqueID", "Complex3")]
[Export(typeof(ITemplateDataType))]
public sealed class Complex3TemplateType : TemplateDataType<Complex3TemplateData>
{
}
