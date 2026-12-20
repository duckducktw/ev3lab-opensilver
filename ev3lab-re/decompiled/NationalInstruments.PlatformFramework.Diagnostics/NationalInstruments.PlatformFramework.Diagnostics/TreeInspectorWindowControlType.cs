using System.ComponentModel.Composition;
using NationalInstruments.Composition.Localization.Restricted;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.PlatformFramework.Diagnostics;

[Name(typeof(TreeInspectorWindowControl))]
[ExportMetadata("Weight", 0.5)]
[ExportMetadata("DefaultCreationMode", ToolWindowCreationMode.Pinned)]
[ExportMetadata("ForceOpenPinned", false)]
[ExportMetadata("UniqueID", "{904b435c-a447-4a94-a5f8-d9317b9eaa83}")]
[ExportMetadata("SmallImagePath", "")]
[ExportMetadata("LargeImagePath", "")]
[ExportMetadata("DefaultCreationTime", ToolWindowCreationTime.UserRequested)]
[Export(typeof(IToolWindowType))]
[ExportMetadata("DefaultLocation", ToolWindowLocation.BottomLeftDock)]
[ExportMetadata("AssociatedDocumentType", "")]
public class TreeInspectorWindowControlType : ToolWindowType<TreeInspectorWindowControl>
{
}
