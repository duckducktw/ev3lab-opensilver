using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.X3.ClientInterfaces;

public class ClientRequestList
{
	[SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays", Justification = "TODO")]
	public ClientRequest[] List { get; set; }

	public ClientRequestList()
	{
	}

	public ClientRequestList(ClientRequest request)
	{
		List = new ClientRequest[1] { request };
	}
}
