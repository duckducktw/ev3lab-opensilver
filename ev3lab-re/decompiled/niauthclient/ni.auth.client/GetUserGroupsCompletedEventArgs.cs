using System;
using System.ComponentModel;
using System.Net;

namespace ni.auth.client;

public class GetUserGroupsCompletedEventArgs : AsyncCompletedEventArgs
{
	public string Username { get; private set; }

	public HttpStatusCode Code { get; private set; }

	public Group[] Groups { get; private set; }

	public GetUserGroupsCompletedEventArgs(Exception e, HttpStatusCode code, string username, Group[] groups, object userState)
		: base(e, cancelled: false, userState)
	{
		Username = username;
		Code = code;
		Groups = groups;
	}
}
