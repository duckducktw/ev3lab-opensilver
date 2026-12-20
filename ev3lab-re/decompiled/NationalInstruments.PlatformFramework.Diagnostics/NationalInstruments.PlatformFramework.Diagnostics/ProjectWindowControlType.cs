using System.ComponentModel.Composition;
using NationalInstruments.Composition.Localization.Restricted;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.PlatformFramework.Diagnostics;

[ExportMetadata("DefaultCreationMode", ToolWindowCreationMode.Pinned)]
[ExportMetadata("LargeImagePath", "")]
[Export(typeof(IToolWindowType))]
[ExportMetadata("UniqueID", "{F825E5B5-76A7-492f-B06A-8C833DC83DB8}")]
[Name(typeof(ProjectWindowControl))]
[ExportMetadata("SmallImagePath", "")]
[ExportMetadata("AssociatedDocumentType", "")]
[ExportMetadata("DefaultCreationTime", ToolWindowCreationTime.UserRequested)]
[ExportMetadata("ForceOpenPinned", false)]
[ExportMetadata("DefaultLocation", ToolWindowLocation.BottomLeftDock)]
[ExportMetadata("Weight", 0.5)]
public class ProjectWindowControlType : ToolWindowType<ProjectWindowControl>
{
}
