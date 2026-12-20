using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;

namespace Microsoft.Silverlight.Testing.Service;

public class SimpleXElement
{
	private List<SimpleXElement> _children;

	private Dictionary<string, string> _attributes;

	private string _name;

	private string _namespace;

	public string Name => _name;

	public string Value { get; set; }

	private SimpleXElement()
	{
		_children = new List<SimpleXElement>();
		_attributes = new Dictionary<string, string>();
	}

	public SimpleXElement(string elementName)
		: this()
	{
		_name = elementName;
	}

	public SimpleXElement(string elementName, string ns)
		: this(elementName)
	{
		_namespace = ns;
	}

	private SimpleXElement(XmlReader newElementReader)
		: this()
	{
		ParseInternal(newElementReader, isFirst: true);
	}

	public void SetElementValue(string elementName, string value)
	{
		SimpleXElement simpleXElement = new SimpleXElement(elementName);
		simpleXElement.Value = value;
		Add(simpleXElement);
	}

	public void SetElementValue(string elementName, string value, string xmlNamespace)
	{
		SimpleXElement simpleXElement = new SimpleXElement(elementName, xmlNamespace);
		simpleXElement.Value = value;
		Add(simpleXElement);
	}

	public void SetAttributeValue(string attribute, string value)
	{
		_attributes[attribute] = value;
	}

	public void SetValue(string value)
	{
		Value = value;
	}

	public string Attribute(string name)
	{
		if (_attributes.ContainsKey(name))
		{
			return _attributes[name];
		}
		return null;
	}

	public void Add(SimpleXElement child)
	{
		_children.Add(child);
	}

	public IEnumerable<SimpleXElement> Descendants(string elementName)
	{
		if (_children == null)
		{
			yield break;
		}
		foreach (SimpleXElement child in _children)
		{
			if (child.Name == elementName)
			{
				yield return child;
			}
			foreach (SimpleXElement item in child.Descendants(elementName))
			{
				yield return item;
			}
		}
	}

	public static SimpleXElement Parse(string xml)
	{
		SimpleXElement simpleXElement = new SimpleXElement();
		using XmlReader reader = XmlReader.Create(new StringReader(xml));
		simpleXElement.ParseInternal(reader, isFirst: true);
		return simpleXElement;
	}

	private void ParseInternal(XmlReader reader, bool isFirst)
	{
		bool flag = false;
		do
		{
			switch (reader.NodeType)
			{
			case XmlNodeType.Element:
				if (isFirst)
				{
					_name = reader.Name;
					isFirst = false;
					flag = true;
					if (reader.HasAttributes)
					{
						while (reader.MoveToNextAttribute())
						{
							_attributes.Add(reader.Name, reader.Value);
						}
					}
					if (reader.IsEmptyElement)
					{
						return;
					}
				}
				else
				{
					_children.Add(new SimpleXElement(reader));
				}
				break;
			case XmlNodeType.EndElement:
				if (!flag)
				{
					return;
				}
				break;
			case XmlNodeType.Text:
				Value = reader.Value;
				break;
			}
		}
		while (reader.Read());
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.OmitXmlDeclaration = true;
		xmlWriterSettings.NamespaceHandling = NamespaceHandling.OmitDuplicates;
		xmlWriterSettings.IndentChars = "  ";
		xmlWriterSettings.Indent = true;
		XmlWriterSettings settings = xmlWriterSettings;
		using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder, settings))
		{
			xmlWriter.WriteStartDocument();
			WriteElement(xmlWriter);
			xmlWriter.WriteEndDocument();
		}
		return stringBuilder.ToString();
	}

	private void WriteElement(XmlWriter w)
	{
		if (_namespace == null)
		{
			w.WriteStartElement(Name);
		}
		else
		{
			w.WriteStartElement(Name, _namespace);
		}
		foreach (string key in _attributes.Keys)
		{
			w.WriteAttributeString(key, _attributes[key]);
		}
		if (Value != null)
		{
			w.WriteValue(Value);
		}
		foreach (SimpleXElement child in _children)
		{
			child.WriteElement(w);
		}
		w.WriteEndElement();
	}
}
