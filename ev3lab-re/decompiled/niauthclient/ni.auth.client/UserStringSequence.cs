using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Xml.Serialization;

namespace ni.auth.client;

[GeneratedCode("xsd", "2.0.50727.3038")]
[DebuggerStepThrough]
[XmlRoot(IsNullable = false, ElementName = "Users")]
public class UserStringSequence
{
	private List<string> userField = new List<string>();

	[XmlElement("User")]
	public string[] _User
	{
		get
		{
			return userField.ToArray();
		}
		set
		{
			userField.Clear();
			if (value != null)
			{
				userField.AddRange(value);
			}
		}
	}

	[XmlIgnore]
	public List<string> User
	{
		get
		{
			return userField;
		}
		set
		{
			userField.Clear();
			if (value != null)
			{
				userField = value;
			}
		}
	}
}
