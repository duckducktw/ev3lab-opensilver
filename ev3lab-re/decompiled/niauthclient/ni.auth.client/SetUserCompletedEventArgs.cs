using System.ComponentModel;
using System.Net;

namespace ni.auth.client;

public class SetUserCompletedEventArgs : AsyncCompletedEventArgs
{
	public string Username { get; private set; }

	public HttpStatusCode Code { get; private set; }

	public SetUserCompletedEventArgs(WebException e, HttpStatusCode code, string username, object userState)
		: base(e, cancelled: false, userState)
	{
		Username = username;
		Code = code;
	}
}
