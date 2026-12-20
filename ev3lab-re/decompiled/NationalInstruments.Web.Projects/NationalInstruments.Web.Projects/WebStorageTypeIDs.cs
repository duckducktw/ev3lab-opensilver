using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.Web.Projects;

[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "IDs", Justification = "TODO")]
public static class WebStorageTypeIDs
{
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Ni", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	public static readonly Guid NiWebStorageID = new Guid("{4C3BB88A-4DF2-46EA-AFF4-A2070281AA03}");

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	public static readonly Guid IsolatedStorageID = new Guid("{7A3B8D2F-BF21-46E8-A9F4-41C38C3474B9}");
}
