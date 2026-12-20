using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Shell;

public class UserSetting : ISerializableUserSetting, IUserSetting, IXmlSerializable, INotifyPropertyChanged
{
	private Element _element;

	private string _key;

	private string _serializedRoot;

	private string _serializedPath;

	public Element Element
	{
		get
		{
			return _element;
		}
		private set
		{
			_element = value;
		}
	}

	public string Key
	{
		get
		{
			return _key;
		}
		private set
		{
			_key = value;
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public UserSetting()
	{
	}

	public UserSetting(Element element, string key)
	{
		Element = element;
		Key = key;
	}

	protected void NotifyPropertyChanged(string property)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(property));
		}
	}

	public XmlSchema GetSchema()
	{
		return null;
	}

	public void ReadXml(XmlReader reader)
	{
		reader.MoveToContent();
		Key = reader.LocalName;
		_serializedRoot = reader.GetAttribute("Root");
		_serializedPath = reader.GetAttribute("Path");
		OnReadXml(reader);
		reader.ReadStartElement();
	}

	public void WriteXml(XmlWriter writer)
	{
		string value = null;
		SourceFile sourceFile = Element as SourceFile;
		Envoy envoy = Element as Envoy;
		Definition definition = Element as Definition;
		Project project = Element as Project;
		IQualifiedObject firstSelfAndAncestorOfType = Element.GetFirstSelfAndAncestorOfType<IQualifiedObject>();
		if (sourceFile != null)
		{
			value = "SourceFile";
		}
		else if (envoy != null)
		{
			value = "Envoy";
		}
		else if (project != null)
		{
			value = "Project";
		}
		else if (definition != null)
		{
			value = "Definition";
		}
		else if (firstSelfAndAncestorOfType != null)
		{
			value = firstSelfAndAncestorOfType.Name.ToEncodedString();
		}
		if (!string.IsNullOrEmpty(value))
		{
			writer.WriteAttributeString("Root", value);
		}
		if (Element is Connectable connectable)
		{
			writer.WriteAttributeString("Path", connectable.IdentifierPath);
		}
		OnWriteXml(writer);
	}

	public void BindToItem(Envoy item)
	{
		if (_serializedRoot == "Envoy")
		{
			Element = item;
		}
		else if (_serializedRoot == "Project")
		{
			Element = item.Project;
		}
		else if (_serializedRoot == "SourceFile")
		{
			Element = item.File;
		}
		else if (_serializedRoot == "Definition")
		{
			Element = item.Definition;
		}
		else if (!string.IsNullOrEmpty(_serializedRoot))
		{
			Element = item.Definition.Resolve(new QualifiedName(_serializedRoot)).FirstOrDefault() as Element;
		}
		RootDiagram rootDiagram = Element as RootDiagram;
		if (!string.IsNullOrEmpty(_serializedPath) && rootDiagram != null)
		{
			Element = rootDiagram.GetConnectableWithPath(_serializedPath);
		}
		OnBindToItem(item);
	}

	protected virtual void OnReadXml(XmlReader reader)
	{
	}

	protected virtual void OnWriteXml(XmlWriter writer)
	{
	}

	protected virtual void OnBindToItem(Envoy item)
	{
	}

	protected virtual void Initialize(Element element)
	{
		Element = element;
	}
}
