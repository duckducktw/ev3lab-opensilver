using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.CompilerVisualizations.Rxe;

[ExportMetadata("DefaultCreationTime", ToolWindowCreationTime.UserRequested)]
[ExportMetadata("Weight", 0.5)]
[ExportMetadata("ForceOpenPinned", false)]
[ExportMetadata("LargeImagePath", "")]
[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Rxe", Justification = "TODO")]
[Export(typeof(IToolWindowType))]
[ExportMetadata("UniqueID", "{BD4709B6-D2E4-4926-81F5-FF2EFBF0AFB6}")]
[ExportMetadata("AssociatedDocumentType", "")]
[ExportMetadata("SmallImagePath", "")]
[ExportMetadata("Name", "RXE Viewer")]
[ExportMetadata("DefaultCreationMode", ToolWindowCreationMode.Pinned)]
[ExportMetadata("DefaultLocation", ToolWindowLocation.BottomRightDock)]
public class RxeViewType : ToolWindowType<RxeViewControl>
{
}
