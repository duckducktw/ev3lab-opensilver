using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Xml.Serialization;

namespace ni.auth.client;

[GeneratedCode("xsd", "2.0.50727.3038")]
[XmlRoot(IsNullable = false, ElementName = "Permissions")]
[DebuggerStepThrough]
public class PermissionStringSequence
{
	private List<string> permissionField = new List<string>();

	[XmlElement("Permission")]
	public string[] _Permission
	{
		get
		{
			return permissionField.ToArray();
		}
		set
		{
			permissionField.Clear();
			if (value != null)
			{
				permissionField.AddRange(value);
			}
		}
	}

	[XmlIgnore]
	public List<string> Permission
	{
		get
		{
			return permissionField;
		}
		set
		{
			permissionField.Clear();
			if (value != null)
			{
				permissionField.AddRange(value);
			}
		}
	}
}
