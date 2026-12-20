using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.X3.ClientInterfaces;

public class RequestCompletedEventArgs : AsyncCompletedEventArgs
{
	private ClientResponse _response;

	public ClientResponse Response
	{
		get
		{
			RaiseExceptionIfNecessary();
			return _response;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "cancelled", Justification = "TODO")]
	public RequestCompletedEventArgs(Exception error, bool cancelled, object userState, ClientResponse response)
		: base(cancelled ? null : error, cancelled, userState)
	{
		_response = response;
	}
}
