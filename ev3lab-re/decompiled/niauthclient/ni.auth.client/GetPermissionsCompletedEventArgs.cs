using System.Net;

namespace ni.auth.client;

public class GetPermissionsCompletedEventArgs : OpCompletedEventArgs<PermissionCollection>
{
	public Permission[] Permissions
	{
		get
		{
			if (Data != null)
			{
				return Data.Permission;
			}
			return null;
		}
	}

	public GetPermissionsCompletedEventArgs()
		: base(HttpStatusCode.OK, (object)null)
	{
	}

	public GetPermissionsCompletedEventArgs(PermissionCollection perms, HttpStatusCode code, object userState)
		: base(code, userState)
	{
		Data = perms;
	}
}
