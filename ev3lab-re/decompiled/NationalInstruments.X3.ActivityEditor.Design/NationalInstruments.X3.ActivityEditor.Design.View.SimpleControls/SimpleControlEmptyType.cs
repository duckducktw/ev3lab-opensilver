using System.ComponentModel.Composition;
using NationalInstruments.GuidedHelpFramework.Interfaces;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

[PartCreationPolicy(CreationPolicy.Shared)]
[Export(typeof(ISimpleControlType))]
[ExportMetadata("UniqueID", "Empty")]
public sealed class SimpleControlEmptyType : SimpleControlType<SimpleControlEmpty>
{
}
