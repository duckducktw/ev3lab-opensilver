using System.ComponentModel.Composition;
using NationalInstruments.Composition.Localization.Restricted;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.ProjectExplorer.Presentation;

[ExportMetadata("ForceOpenPinned", false)]
[ExportMetadata("DefaultCreationTime", ToolWindowCreationTime.UserRequested)]
[ExportMetadata("DefaultCreationMode", ToolWindowCreationMode.Pinned)]
[ExportMetadata("DefaultLocation", ToolWindowLocation.BottomLeftDock)]
[ExportMetadata("AssociatedDocumentType", "")]
[ExportMetadata("Weight", 0.5)]
[Name(typeof(ProjectExplorerWindowControl))]
[Export(typeof(IToolWindowType))]
[ExportMetadata("UniqueID", "{93F86101-6C34-42ED-8688-9D7C421B8A81}")]
[ExportMetadata("LargeImagePath", "")]
[ExportMetadata("SmallImagePath", "")]
public class ProjectExplorerWindowControlType : ToolWindowType<ProjectExplorerWindowControl>
{
}
