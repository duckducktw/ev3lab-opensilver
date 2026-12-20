using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Xml.Serialization;

namespace ni.auth.client;

[DebuggerStepThrough]
[XmlRoot(IsNullable = false, ElementName = "Users")]
[GeneratedCode("xsd", "2.0.50727.3038")]
public class UserCollection
{
	private User[] userField;

	[XmlElement("User")]
	public User[] User
	{
		get
		{
			return userField;
		}
		set
		{
			userField = value;
		}
	}
}
