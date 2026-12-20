using System.ComponentModel.Composition;
using NationalInstruments.GuidedHelpFramework.Interfaces;

namespace NationalInstruments.GuidedHelpFramework.Model.SimpleData;

[ExportMetadata("UniqueID", "HTML")]
[PartCreationPolicy(CreationPolicy.Shared)]
[Export(typeof(ISimpleDataType))]
public sealed class HtmlSimpleDataType : SimpleDataType<HtmlSimpleData>
{
}
