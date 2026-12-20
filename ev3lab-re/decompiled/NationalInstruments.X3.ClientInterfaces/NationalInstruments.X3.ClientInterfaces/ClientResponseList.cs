using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.X3.ClientInterfaces;

public class ClientResponseList
{
	[SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays", Justification = "TODO")]
	public ClientResponse[] List { get; set; }

	public ClientResponseList()
	{
	}

	public ClientResponseList(ClientResponse response)
	{
		List = new ClientResponse[1] { response };
	}
}
