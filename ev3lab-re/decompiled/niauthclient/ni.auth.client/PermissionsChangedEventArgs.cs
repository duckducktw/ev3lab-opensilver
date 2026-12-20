namespace ni.auth.client;

public class PermissionsChangedEventArgs
{
	public Permission[] OldPermissions { get; private set; }

	public Permission[] Permissions { get; private set; }

	internal PermissionsChangedEventArgs(Permission[] oldPermissions, Permission[] newPermissions)
	{
		OldPermissions = oldPermissions;
		Permissions = newPermissions;
	}
}
