using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Xml;

namespace NationalInstruments.PropertyEditing.Design;

public abstract class XmlAttributeTableBuilder : IAttributeTableBuilder
{
	private delegate void ElementReader(XmlReader reader, object userData);

	private const string RootName = "PropertyMetadata";

	private const string OwningTypeName = "MetadataOwner";

	private const string MemberName = "MemberName";

	private const string TypeName = "TypeName";

	private const string PlatformName = "Platform";

	private const string Platform = "Silverlight";

	private bool _hasRead;

	private Dictionary<string, AttributeTable> _attributeTables = new Dictionary<string, AttributeTable>();

	[ImportMany]
	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public IEnumerable<Lazy<IAttributeReader, IAttributeInfo>> Readers { get; set; }

	public abstract Stream OpenResourceStream();

	private void InitFromResource()
	{
		Stream stream = OpenResourceStream();
		try
		{
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.IgnoreComments = true;
			xmlReaderSettings.IgnoreWhitespace = true;
			xmlReaderSettings.IgnoreProcessingInstructions = true;
			using XmlReader reader = XmlReader.Create(stream, xmlReaderSettings);
			stream = null;
			ReadXmlResource(reader);
		}
		finally
		{
			stream?.Close();
		}
		_hasRead = true;
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "wedon'twantthistocrashus")]
	private void ReadXmlResource(XmlReader reader)
	{
		try
		{
			if (reader.MoveToContent() == XmlNodeType.Element && reader.Name == "PropertyMetadata")
			{
				ReadListOfElements(reader, ReadMetadataOwner, null);
				return;
			}
			throw new XmlException("unknown document");
		}
		catch (Exception)
		{
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void ReadListOfElements(XmlReader reader, ElementReader elementReader, object userData)
	{
		while (reader.Read())
		{
			switch (reader.NodeType)
			{
			case XmlNodeType.EndElement:
				return;
			case XmlNodeType.Element:
				break;
			default:
				throw new XmlException("unknown node type while reading list");
			}
			elementReader(reader, userData);
		}
	}

	private void ReadMetadataOwner(XmlReader reader, object unused)
	{
		if (reader.Name != "MetadataOwner")
		{
			throw new XmlException("bad element type for metadata owner");
		}
		string text = null;
		string attribute = reader.GetAttribute("Platform");
		if (attribute == null || attribute == "Silverlight")
		{
			text = reader.GetAttribute("TypeName");
		}
		else
		{
			Skip(reader, "MetadataOwner");
		}
		if (text != null)
		{
			ReadListOfElements(reader, ReadMemberInfo, text);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void Skip(XmlReader reader, string nodeNameToSkip)
	{
		while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !(reader.LocalName == nodeNameToSkip)))
		{
		}
	}

	private void ReadMemberInfo(XmlReader reader, object owningTypeNameObject)
	{
		string owningType = (string)owningTypeNameObject;
		string attribute = reader.GetAttribute("Name");
		if (!string.IsNullOrEmpty(attribute))
		{
			List<Attribute> list = new List<Attribute>();
			ReadListOfElements(reader, ReadCustomAttribute, list);
			RegisterAttributes(owningType, attribute, list);
		}
	}

	private void ReadCustomAttribute(XmlReader xmlReader, object objectList)
	{
		List<Attribute> list = (List<Attribute>)objectList;
		Lazy<IAttributeReader, IAttributeInfo> lazy = Readers.FirstOrDefault((Lazy<IAttributeReader, IAttributeInfo> ar) => ar.Metadata.AttributeName == xmlReader.Name);
		if (lazy != null)
		{
			list.Add(lazy.Value.ReadAttribute(xmlReader));
			return;
		}
		throw new UnknownAttributeException(xmlReader.Name);
	}

	private void RegisterAttributes(string owningType, string member, List<Attribute> attributes)
	{
		if (!_attributeTables.TryGetValue(owningType, out var value))
		{
			value = new AttributeTable();
			_attributeTables[owningType] = value;
		}
		value.AddAttributes(member, attributes);
	}

	public bool ContainsAttributesForType(Type t)
	{
		if (!_hasRead)
		{
			InitFromResource();
		}
		return _attributeTables.ContainsKey(TypeToTableKey(t));
	}

	public AttributeTable BuildTableForType(Type t)
	{
		if (!_hasRead)
		{
			InitFromResource();
		}
		if (_attributeTables.TryGetValue(TypeToTableKey(t), out var value))
		{
			return value;
		}
		return null;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private string TypeToTableKey(Type t)
	{
		return t.Namespace + "." + t.Name;
	}
}
