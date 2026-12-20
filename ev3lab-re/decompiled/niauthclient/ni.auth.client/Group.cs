using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Xml.Serialization;

namespace ni.auth.client;

[DebuggerStepThrough]
[XmlRoot(IsNullable = false)]
[GeneratedCode("xsd", "2.0.50727.3038")]
public class Group : Principal
{
	private PermissionStringSequence permissionsField;

	private UserStringSequence usersField;

	public PermissionStringSequence Permissions
	{
		get
		{
			return permissionsField;
		}
		set
		{
			permissionsField = value;
		}
	}

	public UserStringSequence Users
	{
		get
		{
			return usersField;
		}
		set
		{
			usersField = value;
		}
	}

	public bool IsGroupMember(string username)
	{
		return Users.User.Contains(username);
	}
}
