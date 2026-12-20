using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.X3.ServerInterfaces;

public abstract class ServerMessage
{
	[SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays", Justification = "TODO")]
	public static Type[] AllClasses => new Type[5]
	{
		typeof(ServerShuttingDownMessage),
		typeof(OpenFileFromShellMessage),
		typeof(GetMainMenuMessage),
		typeof(MenuItemSelectedMessage),
		typeof(FileDialogFinishedMessage)
	};
}
