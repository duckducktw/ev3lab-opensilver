using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Xml.Serialization;

namespace ni.auth.client;

[DebuggerStepThrough]
[XmlRoot(IsNullable = false, ElementName = "Permissions")]
[GeneratedCode("xsd", "2.0.50727.3038")]
public class PermissionCollection
{
	private Permission[] permissionField;

	[XmlElement("Permission")]
	public Permission[] Permission
	{
		get
		{
			return permissionField;
		}
		set
		{
			permissionField = value;
		}
	}
}
