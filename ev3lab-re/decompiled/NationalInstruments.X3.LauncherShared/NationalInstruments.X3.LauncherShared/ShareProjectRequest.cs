using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.X3.LauncherShared;

public class ShareProjectRequest : LauncherRequest
{
	public string ProjectPath { get; set; }

	[SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings", Justification = "TODO")]
	public string WebsiteUrl { get; set; }
}
