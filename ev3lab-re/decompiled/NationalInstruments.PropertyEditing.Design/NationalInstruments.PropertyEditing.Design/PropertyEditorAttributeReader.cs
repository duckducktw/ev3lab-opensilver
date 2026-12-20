using System;
using System.ComponentModel.Composition;
using System.Xml;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.PropertyEditing.Design;

[Export(typeof(IAttributeReader))]
[ExportMetadata("AttributeName", "PropertyEditorAttribute")]
[PartCreationPolicy(CreationPolicy.Shared)]
public class PropertyEditorAttributeReader : IAttributeReader
{
	public Attribute ReadAttribute(XmlReader reader)
	{
		string attribute = reader.GetAttribute("EditorAssemblyQualifedName");
		return new PropertyEditorAttribute(attribute);
	}
}
