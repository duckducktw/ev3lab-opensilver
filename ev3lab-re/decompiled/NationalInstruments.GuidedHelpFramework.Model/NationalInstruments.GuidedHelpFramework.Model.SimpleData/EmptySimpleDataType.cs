using System.ComponentModel.Composition;
using NationalInstruments.GuidedHelpFramework.Interfaces;

namespace NationalInstruments.GuidedHelpFramework.Model.SimpleData;

[Export(typeof(ISimpleDataType))]
[ExportMetadata("UniqueID", "Empty")]
[PartCreationPolicy(CreationPolicy.Shared)]
public sealed class EmptySimpleDataType : SimpleDataType<EmptySimpleData>
{
}
