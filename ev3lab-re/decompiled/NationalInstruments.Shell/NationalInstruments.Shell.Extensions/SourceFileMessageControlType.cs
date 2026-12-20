using System.ComponentModel.Composition;
using NationalInstruments.Composition.Localization.Restricted;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Shell.Extensions;

[Export(typeof(IToolWindowType))]
[ExportMetadata("SmallImagePath", "")]
[ExportMetadata("LargeImagePath", "")]
[ExportMetadata("ForceOpenPinned", false)]
[ExportMetadata("UniqueID", "{72562866-AA95-49b2-BE38-4C78FE7C2B1A}")]
[Name(typeof(SourceFileMessageControl))]
[ExportMetadata("DefaultCreationTime", ToolWindowCreationTime.Startup)]
[ExportMetadata("DefaultCreationMode", ToolWindowCreationMode.Unpinned)]
[ExportMetadata("DefaultLocation", ToolWindowLocation.Bottom)]
[ExportMetadata("AssociatedDocumentType", "")]
[ExportMetadata("Weight", 0.5)]
public class SourceFileMessageControlType : ToolWindowType<SourceFileMessageControl>
{
}
