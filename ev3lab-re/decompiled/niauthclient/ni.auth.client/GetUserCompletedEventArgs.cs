using System.Net;

namespace ni.auth.client;

public class GetUserCompletedEventArgs : OpCompletedEventArgs<User>
{
	public User User
	{
		get
		{
			if (Data != null)
			{
				return Data;
			}
			return null;
		}
	}

	public GetUserCompletedEventArgs(User u, HttpStatusCode code, object userState)
		: base(code, userState)
	{
		Data = u;
	}
}
