using System.Net;

namespace ni.auth.client;

public class GetUsersCompletedEventArgs : OpCompletedEventArgs<UserCollection>
{
	public User[] Users
	{
		get
		{
			if (Data != null)
			{
				return Data.User;
			}
			return null;
		}
	}

	public GetUsersCompletedEventArgs(UserCollection users, HttpStatusCode code, object userState)
		: base(code, userState)
	{
		Data = users;
	}
}
