using System.Net;

namespace ni.auth.client;

public class GetAuthDBCompletedEventArgs : OpCompletedEventArgs<AuthDB>
{
	private PermissionCollection _Permissions;

	private UserCollection _Users;

	private GroupCollection _Groups;

	public Permission[] Permissions => _Permissions.Permission;

	public User[] Users => _Users.User;

	public Group[] Groups => _Groups.Group;

	public GetAuthDBCompletedEventArgs(AuthDB db, HttpStatusCode code, object userState)
		: base(code, userState)
	{
		if (db != null)
		{
			_Permissions = db.Permissions;
			_Users = db.Users;
			_Groups = db.Groups;
		}
		Code = code;
	}
}
