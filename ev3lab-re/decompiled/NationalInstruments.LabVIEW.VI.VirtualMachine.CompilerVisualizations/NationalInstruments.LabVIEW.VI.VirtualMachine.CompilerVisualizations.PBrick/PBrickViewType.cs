using System.ComponentModel.Composition;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.CompilerVisualizations.PBrick;

[ExportMetadata("ForceOpenPinned", false)]
[ExportMetadata("SmallImagePath", "")]
[ExportMetadata("DefaultCreationTime", ToolWindowCreationTime.UserRequested)]
[ExportMetadata("DefaultCreationMode", ToolWindowCreationMode.Pinned)]
[ExportMetadata("DefaultLocation", ToolWindowLocation.BottomRightDock)]
[ExportMetadata("AssociatedDocumentType", "")]
[ExportMetadata("Weight", 0.5)]
[ExportMetadata("LargeImagePath", "")]
[Export(typeof(IToolWindowType))]
[ExportMetadata("UniqueID", "{658190E3-007E-47FF-9226-9206294768DE}")]
[ExportMetadata("Name", "PBrick Viewer")]
public class PBrickViewType : ToolWindowType<PBrickView>
{
}
