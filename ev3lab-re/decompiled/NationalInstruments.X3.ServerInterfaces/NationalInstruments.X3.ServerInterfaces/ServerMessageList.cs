using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.X3.ServerInterfaces;

public class ServerMessageList
{
	[SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays", Justification = "TODO")]
	public ServerMessage[] List { get; set; }

	public ServerMessageList()
	{
	}

	public ServerMessageList(ServerMessage message)
	{
		List = new ServerMessage[1] { message };
	}
}
