using System.ComponentModel.Composition;

namespace NationalInstruments.GuidedHelpFramework.Model;

[PartCreationPolicy(CreationPolicy.Shared)]
[ExportMetadata("UniqueID", "Complex2")]
[Export(typeof(ITemplateDataType))]
public sealed class Complex2TemplateType : TemplateDataType<Complex2TemplateData>
{
}
