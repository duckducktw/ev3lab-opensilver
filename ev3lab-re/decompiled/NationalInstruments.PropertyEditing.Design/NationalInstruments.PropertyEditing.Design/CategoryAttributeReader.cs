using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Xml;

namespace NationalInstruments.PropertyEditing.Design;

[Export(typeof(IAttributeReader))]
[PartCreationPolicy(CreationPolicy.Shared)]
[ExportMetadata("AttributeName", "CategoryAttribute")]
public sealed class CategoryAttributeReader : IAttributeReader
{
	public Attribute ReadAttribute(XmlReader reader)
	{
		string attribute = reader.GetAttribute("Category");
		return new CategoryAttribute(attribute);
	}
}
