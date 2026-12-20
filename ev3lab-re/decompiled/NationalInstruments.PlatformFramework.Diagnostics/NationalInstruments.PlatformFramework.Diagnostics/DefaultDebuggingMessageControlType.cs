using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.PlatformFramework.Diagnostics;

[ExportMetadata("ForceOpenPinned", false)]
[Export(typeof(IToolWindowType))]
[ExportMetadata("UniqueID", "{95D29A0E-0F6B-4F46-9A0D-586CC0DD8696}")]
[ExportMetadata("Name", "Debugging Message")]
[ExportMetadata("SmallImagePath", "")]
[ExportMetadata("LargeImagePath", "")]
[ExportMetadata("DefaultCreationTime", ToolWindowCreationTime.UserRequested)]
[ExportMetadata("DefaultCreationMode", ToolWindowCreationMode.Unpinned)]
[ExportMetadata("DefaultLocation", ToolWindowLocation.TopRightDock)]
[ExportMetadata("AssociatedDocumentType", "")]
[ExportMetadata("Weight", 0.5)]
public class DefaultDebuggingMessageControlType : ToolWindowType<DebuggingMessageControl>
{
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	public const string UniqueID = "{95D29A0E-0F6B-4F46-9A0D-586CC0DD8696}";
}
