using System.Net;

namespace ni.auth.client;

public class GetGroupsCompletedEventArgs : OpCompletedEventArgs<GroupCollection>
{
	public Group[] Groups
	{
		get
		{
			if (Data != null)
			{
				return Data.Group;
			}
			return null;
		}
	}

	public GetGroupsCompletedEventArgs(GroupCollection groups, HttpStatusCode code, object userState)
		: base(code, userState)
	{
		Data = groups;
	}
}
