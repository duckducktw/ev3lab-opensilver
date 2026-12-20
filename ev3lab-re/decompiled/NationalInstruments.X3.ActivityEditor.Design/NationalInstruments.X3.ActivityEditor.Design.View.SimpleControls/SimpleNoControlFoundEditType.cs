using System.ComponentModel.Composition;
using NationalInstruments.GuidedHelpFramework.Interfaces;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

[PartCreationPolicy(CreationPolicy.Shared)]
[ExportMetadata("UniqueID", "NoControlFound")]
[Export(typeof(ISimpleControlType))]
public sealed class SimpleNoControlFoundEditType : SimpleControlType<SimpleNoControlFound>
{
}
