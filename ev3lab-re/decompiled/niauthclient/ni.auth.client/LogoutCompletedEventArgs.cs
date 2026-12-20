using System.Net;

namespace ni.auth.client;

public class LogoutCompletedEventArgs : OpCompletedEventArgs<object>
{
	public LogoutCompletedEventArgs(HttpStatusCode code, object userState)
		: base(code, userState)
	{
	}
}
