using System.ComponentModel.Composition;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.X3.X3VI.Design;

[ExportMetadata("Name", "Palette")]
[ExportMetadata("LargeImagePath", "")]
[ExportMetadata("ForceOpenPinned", false)]
[ExportMetadata("SmallImagePath", "")]
[Export(typeof(IToolWindowType))]
[ExportMetadata("UniqueID", "{CA8AB5D8-ECD0-4362-9B4D-74AE018E0E40}")]
[ExportMetadata("DefaultCreationMode", ToolWindowCreationMode.Pinned)]
[ExportMetadata("Weight", 0.5)]
[ExportMetadata("DefaultCreationTime", ToolWindowCreationTime.UserRequested)]
[ExportMetadata("DefaultLocation", ToolWindowLocation.TopLeftDock)]
[ExportMetadata("AssociatedDocumentType", "")]
public class DesignerPaletteHolderType : ToolWindowType<DesignerPaletteHolder>
{
}
