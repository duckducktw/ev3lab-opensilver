using System.ComponentModel.Composition;
using NationalInstruments.Composition.Localization.Restricted;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.PropertyEditing.Design;

[ExportMetadata("DefaultCreationMode", ToolWindowCreationMode.Unpinned)]
[ExportMetadata("AssociatedDocumentType", "")]
[ExportMetadata("DefaultLocation", ToolWindowLocation.TopRightDock)]
[ExportMetadata("DefaultCreationTime", ToolWindowCreationTime.Startup)]
[ExportMetadata("UniqueID", "{08397118-F8B9-433e-A6F4-2F7A97BDB957}")]
[Name(typeof(PropertyEditorHolder))]
[Export(typeof(IToolWindowType))]
[ExportMetadata("LargeImagePath", "")]
[ExportMetadata("SmallImagePath", "")]
[ExportMetadata("Weight", 0.5)]
[ExportMetadata("ForceOpenPinned", true)]
public class PropertyEditorHolderType : ToolWindowType<PropertyEditorHolder>
{
}
