using System.ComponentModel.Composition;
using NationalInstruments.Shell.Extensions;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.X3.X3VI.Design;

[ExportMetadata("UniqueID", "{8A701AFA-BE17-4099-81E7-58FF8548D3B9}")]
[ExportMetadata("DefaultLocation", ToolWindowLocation.Bottom)]
[ExportMetadata("ForceOpenPinned", false)]
[ExportMetadata("LargeImagePath", "")]
[ExportMetadata("Weight", 0.5)]
[ExportMetadata("Name", "Errors & Warnings")]
[ExportMetadata("SmallImagePath", "")]
[Export(typeof(IToolWindowType))]
[ExportMetadata("DefaultCreationTime", ToolWindowCreationTime.UserRequested)]
[ExportMetadata("DefaultCreationMode", ToolWindowCreationMode.Unpinned)]
[ExportMetadata("AssociatedDocumentType", "")]
public class SourceFileMessageControlType : ToolWindowType<SourceFileMessageControl>
{
}
