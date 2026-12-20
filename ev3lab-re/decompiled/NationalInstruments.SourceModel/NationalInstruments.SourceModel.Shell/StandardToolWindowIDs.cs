using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Shell;

[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "IDs", Justification = "TODO")]
public static class StandardToolWindowIDs
{
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	public static readonly Guid PropertiesWindowID = new Guid("{08397118-F8B9-433e-A6F4-2F7A97BDB957}");

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	public static readonly Guid MessageWindowID = new Guid("{72562866-AA95-49b2-BE38-4C78FE7C2B1A}");

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	public static readonly Guid PaletteWindowID = new Guid("{6C1E63D2-DAAE-45b9-9FFD-7EACFDFEBFCD}");

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	public static readonly Guid ProjectExplorerWindowID = new Guid("{93F86101-6C34-42ED-8688-9D7C421B8A81}");

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	public static readonly Guid CompanionWindowID = new Guid("{0A65E714-E24B-43c7-AFE3-BF5E540F3B70}");

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	public static readonly Guid SearchResultsWindowID = new Guid("{0C68A1EA-0C39-414e-B710-913E41996F2C}");

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	public static readonly Guid OutputWindowID = new Guid("{F847A3C9-11C3-48da-8524-AF86770691C5}");
}
