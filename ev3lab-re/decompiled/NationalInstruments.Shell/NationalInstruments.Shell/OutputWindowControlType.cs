using System.ComponentModel.Composition;
using NationalInstruments.Composition.Localization.Restricted;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Shell;

[ExportMetadata("SmallImagePath", "")]
[ExportMetadata("Weight", 0.5)]
[ExportMetadata("ForceOpenPinned", false)]
[ExportMetadata("DefaultCreationMode", ToolWindowCreationMode.Unpinned)]
[ExportMetadata("DefaultLocation", ToolWindowLocation.Bottom)]
[Export(typeof(IToolWindowType))]
[ExportMetadata("UniqueID", "{F847A3C9-11C3-48da-8524-AF86770691C5}")]
[ExportMetadata("DefaultCreationTime", ToolWindowCreationTime.Startup)]
[ExportMetadata("AssociatedDocumentType", "")]
[ExportMetadata("LargeImagePath", "")]
[Name(typeof(OutputWindowControl))]
public class OutputWindowControlType : ToolWindowType<OutputWindowControl>
{
}
