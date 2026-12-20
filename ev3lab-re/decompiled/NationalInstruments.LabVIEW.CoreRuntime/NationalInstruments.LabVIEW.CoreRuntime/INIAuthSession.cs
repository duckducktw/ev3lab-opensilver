using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.CoreRuntime;

public interface INIAuthSession
{
	Uri HostUri { get; }

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Username", Justification = "TODO")]
	string Username { get; }

	string SessionCookie { get; }

	[SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays", Justification = "This is an array because it is designed to map to what gets returned on the diagram")]
	string[] Permissions { get; }

	bool IsLoggedIn { get; }
}
