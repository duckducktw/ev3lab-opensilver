using System;

namespace NationalInstruments.X3.BrickServerShared;

public class BrickServerRequestUserState
{
	public string Id { get; set; }

	public string IPAddress { get; set; }

	public BrickServerRequestUserState(string ipAddress)
	{
		Id = Guid.NewGuid().ToString();
		IPAddress = ipAddress;
	}
}
