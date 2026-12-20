using System.ComponentModel.Composition;
using NationalInstruments.PlatformFramework.Diagnostics;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.X3.X3VI.Design;

[ExportMetadata("DefaultLocation", ToolWindowLocation.BottomLeftDock)]
[ExportMetadata("ForceOpenPinned", false)]
[ExportMetadata("Name", "Project")]
[ExportMetadata("SmallImagePath", "")]
[ExportMetadata("Weight", 0.5)]
[Export(typeof(IToolWindowType))]
[ExportMetadata("UniqueID", "{F90D16E4-A3E1-451D-8B65-BAD963DB9E26}")]
[ExportMetadata("LargeImagePath", "")]
[ExportMetadata("DefaultCreationTime", ToolWindowCreationTime.UserRequested)]
[ExportMetadata("DefaultCreationMode", ToolWindowCreationMode.Pinned)]
[ExportMetadata("AssociatedDocumentType", "")]
public class ProjectWindowControlType : ToolWindowType<ProjectWindowControl>
{
}
