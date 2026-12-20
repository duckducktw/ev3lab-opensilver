using System;
using System.ComponentModel;
using System.Net;

namespace ni.auth.client;

public class SetAuthDBCompletedEventArgs : AsyncCompletedEventArgs
{
	public HttpStatusCode Code { get; private set; }

	public SetAuthDBCompletedEventArgs(Exception e, HttpStatusCode code, object userState)
		: base(e, cancelled: false, userState)
	{
		Code = code;
	}
}
