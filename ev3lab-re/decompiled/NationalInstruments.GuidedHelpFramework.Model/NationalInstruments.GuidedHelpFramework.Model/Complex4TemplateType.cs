using System.ComponentModel.Composition;

namespace NationalInstruments.GuidedHelpFramework.Model;

[Export(typeof(ITemplateDataType))]
[PartCreationPolicy(CreationPolicy.Shared)]
[ExportMetadata("UniqueID", "Complex4")]
public sealed class Complex4TemplateType : TemplateDataType<Complex4TemplateData>
{
}
