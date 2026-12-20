using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Xml;

namespace NationalInstruments.PropertyEditing.Design;

[Export(typeof(IAttributeReader))]
[ExportMetadata("AttributeName", "EditorBrowsableAttribute")]
[PartCreationPolicy(CreationPolicy.Shared)]
public sealed class EditorBrowsableAttributeReader : IAttributeReader
{
	public Attribute ReadAttribute(XmlReader reader)
	{
		string attribute = reader.GetAttribute("State");
		EditorBrowsableState state = (EditorBrowsableState)Enum.Parse(typeof(EditorBrowsableState), attribute, ignoreCase: true);
		return new EditorBrowsableAttribute(state);
	}
}
