using System.ComponentModel.Composition;
using NationalInstruments.Shell;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.X3.X3VI.Design;

[ExportMetadata("Name", "Output")]
[ExportMetadata("ForceOpenPinned", false)]
[ExportMetadata("SmallImagePath", "")]
[Export(typeof(IToolWindowType))]
[ExportMetadata("UniqueID", "{AE0A038B-306A-4FA0-A032-4D2452F4E00D}")]
[ExportMetadata("Weight", 0.5)]
[ExportMetadata("DefaultCreationTime", ToolWindowCreationTime.UserRequested)]
[ExportMetadata("LargeImagePath", "")]
[ExportMetadata("DefaultCreationMode", ToolWindowCreationMode.Unpinned)]
[ExportMetadata("DefaultLocation", ToolWindowLocation.Bottom)]
[ExportMetadata("AssociatedDocumentType", "")]
public class OutputWindowControlType : ToolWindowType<OutputWindowControl>
{
}
