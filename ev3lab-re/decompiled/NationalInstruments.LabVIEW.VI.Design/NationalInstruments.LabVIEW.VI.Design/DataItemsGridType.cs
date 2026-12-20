using System.ComponentModel.Composition;
using NationalInstruments.Composition.Localization.Restricted;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

[ExportMetadata("UniqueID", "{AA15CFF7-94D8-4e23-9D47-1BC157B3DFE7}")]
[ExportMetadata("ForceOpenPinned", true)]
[Export(typeof(IToolWindowType))]
[Name(typeof(DataItemsGrid))]
[ExportMetadata("SmallImagePath", "")]
[ExportMetadata("LargeImagePath", "")]
[ExportMetadata("DefaultCreationTime", ToolWindowCreationTime.AssociatedDocumentTypeCreation)]
[ExportMetadata("DefaultCreationMode", ToolWindowCreationMode.Unpinned)]
[ExportMetadata("DefaultLocation", ToolWindowLocation.Bottom)]
[ExportMetadata("AssociatedDocumentType", "NationalInstruments.LabVIEW.VI.Modeling.VirtualInstrument")]
[ExportMetadata("Weight", 0.6)]
public class DataItemsGridType : ToolWindowType<DataItemsGrid>
{
}
