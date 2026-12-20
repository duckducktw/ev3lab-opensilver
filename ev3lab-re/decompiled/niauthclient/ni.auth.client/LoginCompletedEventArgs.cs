using System.Net;

namespace ni.auth.client;

public class LoginCompletedEventArgs : OpCompletedEventArgs<object>
{
	public LoginCompletedEventArgs(HttpStatusCode code, object userState)
		: base(code, userState)
	{
	}
}
