using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Xml.Serialization;

namespace ni.auth.client;

[GeneratedCode("xsd", "2.0.50727.3038")]
[XmlRoot(IsNullable = false, ElementName = "Groups")]
[DebuggerStepThrough]
public class GroupCollection
{
	private Group[] groupField;

	[XmlElement("Group")]
	public Group[] Group
	{
		get
		{
			return groupField;
		}
		set
		{
			groupField = value;
		}
	}
}
