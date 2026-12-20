using System.ComponentModel.Composition;
using NationalInstruments.GuidedHelpFramework.Interfaces;

namespace NationalInstruments.GuidedHelpFramework.Model.SimpleData;

[ExportMetadata("UniqueID", "BuildInstructions")]
[PartCreationPolicy(CreationPolicy.Shared)]
[Export(typeof(ISimpleDataType))]
public sealed class BuildInstructionsSimpleDataType : SimpleDataType<BuildInstructionsSimpleData>
{
}
