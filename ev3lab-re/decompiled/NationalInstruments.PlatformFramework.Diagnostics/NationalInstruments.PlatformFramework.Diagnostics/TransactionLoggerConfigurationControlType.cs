using System.ComponentModel.Composition;
using NationalInstruments.Composition.Localization.Restricted;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.PlatformFramework.Diagnostics;

[ExportMetadata("AssociatedDocumentType", "SourceFile")]
[ExportMetadata("DefaultCreationTime", ToolWindowCreationTime.AssociatedDocumentTypeCreation)]
[ExportMetadata("ForceOpenPinned", false)]
[ExportMetadata("UniqueID", "{3057B5AF-5BC4-412f-9B7C-9338BD7A37BF}")]
[Name(typeof(TransactionLoggerConfigurationControl))]
[ExportMetadata("SmallImagePath", "")]
[ExportMetadata("LargeImagePath", "")]
[ExportMetadata("DefaultCreationMode", ToolWindowCreationMode.Pinned)]
[ExportMetadata("Weight", 0.5)]
[ExportMetadata("DefaultLocation", ToolWindowLocation.BottomRightDock)]
public class TransactionLoggerConfigurationControlType : ToolWindowType<TransactionLoggerConfigurationControl>
{
}
