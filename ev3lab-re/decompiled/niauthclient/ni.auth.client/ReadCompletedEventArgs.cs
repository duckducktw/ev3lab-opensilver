using System;
using System.ComponentModel;
using System.Net;

namespace ni.auth.client;

internal class ReadCompletedEventArgs : AsyncCompletedEventArgs
{
	public WebResponse Response { get; private set; }

	public ReadCompletedEventArgs(Exception error, WebResponse response, object userState)
		: base(error, cancelled: false, userState)
	{
		Response = response;
	}
}
