using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Xml.Serialization;

namespace ni.auth.client;

[GeneratedCode("xsd", "2.0.50727.3038")]
[XmlRoot(IsNullable = false)]
[DebuggerStepThrough]
public class AuthDB
{
	private UserCollection userCollectionField;

	private PermissionCollection permissionCollectionField;

	private GroupCollection groupCollectionField;

	public UserCollection Users
	{
		get
		{
			return userCollectionField;
		}
		set
		{
			userCollectionField = value;
		}
	}

	public PermissionCollection Permissions
	{
		get
		{
			return permissionCollectionField;
		}
		set
		{
			permissionCollectionField = value;
		}
	}

	public GroupCollection Groups
	{
		get
		{
			return groupCollectionField;
		}
		set
		{
			groupCollectionField = value;
		}
	}
}
