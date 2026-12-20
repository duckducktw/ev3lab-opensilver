using System.ComponentModel.Composition;
using NationalInstruments.PropertyEditing.Design;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.X3.X3VI.Design;

[ExportMetadata("DefaultLocation", ToolWindowLocation.TopRightDock)]
[ExportMetadata("UniqueID", "{0399FA8C-D9E6-4F22-AC7F-FA39E2E7368B}")]
[ExportMetadata("Weight", 0.5)]
[ExportMetadata("ForceOpenPinned", false)]
[ExportMetadata("Name", "Properties")]
[ExportMetadata("AssociatedDocumentType", "")]
[Export(typeof(IToolWindowType))]
[ExportMetadata("DefaultCreationTime", ToolWindowCreationTime.UserRequested)]
[ExportMetadata("LargeImagePath", "")]
[ExportMetadata("DefaultCreationMode", ToolWindowCreationMode.Unpinned)]
[ExportMetadata("SmallImagePath", "")]
public class PropertyEditorHolderType : ToolWindowType<PropertyEditorHolder>
{
}
