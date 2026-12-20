using System.ComponentModel.Composition;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.X3.X3VI.Design;

[ExportMetadata("UniqueID", "{40799628-A321-4BFB-AE40-19E2B8F0AD6C}")]
[ExportMetadata("AssociatedDocumentType", "NationalInstruments.LabVIEW.VI.Modeling.VirtualInstrument")]
[ExportMetadata("ForceOpenPinned", false)]
[Export(typeof(IToolWindowType))]
[ExportMetadata("Name", "VI Data")]
[ExportMetadata("SmallImagePath", "")]
[ExportMetadata("LargeImagePath", "")]
[ExportMetadata("DefaultCreationTime", ToolWindowCreationTime.UserRequested)]
[ExportMetadata("DefaultCreationMode", ToolWindowCreationMode.Unpinned)]
[ExportMetadata("DefaultLocation", ToolWindowLocation.Bottom)]
[ExportMetadata("Weight", 0.6)]
public class DataItemsGridType : ToolWindowType<DataItemsGrid>
{
}
