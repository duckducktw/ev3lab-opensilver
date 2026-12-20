using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NationalInstruments.Core.Platform.Restricted;

namespace NationalInstruments.SourceModel.Designer;

public class DragInformation : IXmlSerializable
{
	private Collection<string> _xmlElements;

	public DragAction DragAction { get; private set; }

	public IEnumerable<string> XmlElements
	{
		get
		{
			return _xmlElements;
		}
		private set
		{
			if (_xmlElements == null)
			{
				_xmlElements = new Collection<string>();
			}
			_xmlElements.Clear();
			_xmlElements.AddRange(value);
		}
	}

	public string OriginatingDesignerIdentifier { get; private set; }

	public DragInformation()
		: this(string.Empty, DragAction.None)
	{
	}

	public DragInformation(string xmlElement, string originatingDesignerIdentifier, DragAction dragAction)
		: this(originatingDesignerIdentifier, dragAction)
	{
		_xmlElements.Add(xmlElement);
	}

	private DragInformation(string originatingDesignerIdentifier, DragAction dragAction)
		: this(new Collection<string>(), originatingDesignerIdentifier, dragAction)
	{
	}

	public DragInformation(IEnumerable<string> xmlElements, string originatingDesignerIdentifier, DragAction dragAction)
	{
		XmlElements = xmlElements;
		OriginatingDesignerIdentifier = originatingDesignerIdentifier;
		DragAction = dragAction;
	}

	public XmlSchema GetSchema()
	{
		return null;
	}

	public void ReadXml(XmlReader reader)
	{
		string attribute = reader.GetAttribute("DragAction");
		DragAction = (DragAction)Enum.Parse(typeof(DragAction), attribute, ignoreCase: true);
		attribute = reader.GetAttribute("OriginatingDesignerIdentifier");
		OriginatingDesignerIdentifier = attribute;
		Collection<string> collection = new Collection<string>();
		reader.Read();
		while (reader.NodeType != XmlNodeType.EndElement)
		{
			reader.ReadStartElement("XmlElement");
			collection.Add(reader.ReadOuterXml());
			reader.ReadEndElement();
		}
		XmlElements = collection;
	}

	public void WriteXml(XmlWriter writer)
	{
		writer.WriteAttributeString("DragAction", DragAction.ToString());
		writer.WriteAttributeString("OriginatingDesignerIdentifier", OriginatingDesignerIdentifier);
		foreach (string xmlElement in XmlElements)
		{
			writer.WriteStartElement("XmlElement");
			writer.WriteRaw(xmlElement);
			writer.WriteEndElement();
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "i", Justification = "TODO")]
	public static DragInformation ExtractDragInformation(IDataObject iDataObject)
	{
		DragInformation result = null;
		if (iDataObject.GetDataPresent("PersistentObject"))
		{
			result = iDataObject.GetData("PersistentObject") as DragInformation;
		}
		else if (iDataObject.GetDataPresent("System.String"))
		{
			string s = iDataObject.GetData("System.String") as string;
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(DragInformation));
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.IgnoreWhitespace = true;
			StringReader stringReader = new StringReader(s);
			try
			{
				using XmlReader xmlReader = XmlReader.Create(stringReader, xmlReaderSettings);
				stringReader = null;
				try
				{
					result = ((!xmlSerializer.CanDeserialize(xmlReader)) ? TryGenerateDragInformation(xmlReader) : (xmlSerializer.Deserialize(xmlReader) as DragInformation));
				}
				catch (XmlException)
				{
					return null;
				}
			}
			finally
			{
				stringReader?.Dispose();
			}
		}
		return result;
	}

	private static DragInformation TryGenerateDragInformation(XmlReader xmlReader)
	{
		DragInformation dragInformation = new DragInformation();
		dragInformation.DragAction = DragAction.Placement;
		if (xmlReader.LocalName.Equals("MergeScript", StringComparison.OrdinalIgnoreCase))
		{
			dragInformation._xmlElements.Add(xmlReader.ReadOuterXml());
		}
		else
		{
			string item = "<sdk:MergeScript xmlns:sdk=\"http://www.ni.com/SourceModel.xsd\">" + xmlReader.ReadOuterXml() + "</sdk:MergeScript>";
			dragInformation._xmlElements.Add(item);
		}
		return dragInformation;
	}

	public string GenerateSerializedElements()
	{
		using MemoryStream memoryStream = new MemoryStream();
		foreach (string xmlElement in _xmlElements)
		{
			UTF8Encoding uTF8Encoding = new UTF8Encoding();
			byte[] bytes = uTF8Encoding.GetBytes(xmlElement);
			memoryStream.Write(bytes, 0, bytes.Length);
		}
		memoryStream.Seek(0L, SeekOrigin.Begin);
		StreamReader streamReader = new StreamReader(memoryStream);
		return streamReader.ReadToEnd();
	}
}
