using System.ComponentModel.Composition;
using NationalInstruments.Composition.Localization.Restricted;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.SourceModel.Designer;

[ExportMetadata("DefaultLocation", ToolWindowLocation.TopLeftDock)]
[ExportMetadata("SmallImagePath", "")]
[ExportMetadata("LargeImagePath", "")]
[ExportMetadata("AssociatedDocumentType", "")]
[ExportMetadata("Weight", 0.5)]
[Export(typeof(IToolWindowType))]
[ExportMetadata("ForceOpenPinned", false)]
[ExportMetadata("DefaultCreationMode", ToolWindowCreationMode.Pinned)]
[ExportMetadata("UniqueID", "{6C1E63D2-DAAE-45b9-9FFD-7EACFDFEBFCD}")]
[ExportMetadata("DefaultCreationTime", ToolWindowCreationTime.Startup)]
[Name(typeof(DesignerPaletteHolder))]
public class DesignerPaletteHolderType : ToolWindowType<DesignerPaletteHolder>
{
}
