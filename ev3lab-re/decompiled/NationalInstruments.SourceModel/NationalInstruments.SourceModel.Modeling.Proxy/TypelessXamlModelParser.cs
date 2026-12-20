using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Xml;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

[Export(typeof(TypelessXamlModelParser))]
[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Typeless", Justification = "TODO")]
[PartCreationPolicy(CreationPolicy.NonShared)]
public class TypelessXamlModelParser
{
	private XmlReader _reader;

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private Collection<string> _ignorableNamespaces = new Collection<string>();

	private string _currentNamespace;

	[Import]
	public UpdateNameVisitor NameVisitor { get; set; }

	public void Initialize(XmlReader reader)
	{
		_reader = reader;
	}

	public TypelessXamlElement Parse()
	{
		TypelessXamlElement typelessXamlElement = ParseProxy();
		if (NameVisitor != null)
		{
			NameVisitor.UpdateNamespacesForTypelessRoot(typelessXamlElement);
		}
		return typelessXamlElement;
	}

	private TypelessXamlElement ParseProxy()
	{
		_currentNamespace = _reader.NamespaceURI;
		TypelessXamlElement typelessXamlElement = new TypelessXamlElement();
		string localName = _reader.LocalName;
		typelessXamlElement.ParsedType = new NameWithNamespace(localName, _currentNamespace);
		while (_reader.MoveToNextAttribute())
		{
			if (!_reader.Name.Contains("xmlns"))
			{
				string typeNamespace = (string.IsNullOrEmpty(_reader.NamespaceURI) ? _currentNamespace : _reader.NamespaceURI);
				NameWithNamespace key = new NameWithNamespace(_reader.LocalName, typeNamespace);
				if (_reader.Value.StartsWith("{", StringComparison.Ordinal))
				{
					MarkupExtension markupExtension = MarkupExtension.ParseMarkupExtension(_reader.Value);
					PostProcessMarkupExtension(markupExtension);
					typelessXamlElement.AttributePropertyValues.Add(key, markupExtension);
				}
				else
				{
					typelessXamlElement.AttributePropertyValues.Add(key, _reader.Value);
				}
			}
		}
		_reader.MoveToElement();
		int depth = _reader.Depth;
		if (!_reader.IsEmptyElement)
		{
			while (_reader.Read() && (_reader.NodeType != XmlNodeType.EndElement || _reader.Depth != depth))
			{
				if (_reader.IsStartElement())
				{
					if (Enumerable.Contains(_reader.LocalName, '.'))
					{
						ParseElementProperty(typelessXamlElement);
						continue;
					}
					TypelessXamlElement item = ParseProxy();
					typelessXamlElement.ContentObjects.Add(item);
				}
				else if (_reader.HasValue)
				{
					typelessXamlElement.ContentObjects.Add(_reader.Value);
				}
			}
		}
		return typelessXamlElement;
	}

	private void ParseElementProperty(TypelessXamlElement ownerElement)
	{
		string namespaceURI = _reader.NamespaceURI;
		string localName = _reader.LocalName;
		int depth = _reader.Depth;
		int num = 0;
		NameWithNamespace key = new NameWithNamespace(localName, namespaceURI);
		if (_reader.IsEmptyElement)
		{
			ownerElement.Messages.Add(new Message(null, MessageSeverity.Warning, "XAMLParse", 1, new string[0]));
			return;
		}
		while (_reader.Read() && (_reader.NodeType != XmlNodeType.EndElement || _reader.Depth != depth))
		{
			if (_reader.NodeType == XmlNodeType.Text)
			{
				ownerElement.ElementPropertyValues.Add(key, _reader.Value);
				break;
			}
			if (!_reader.IsStartElement())
			{
				continue;
			}
			num++;
			TypelessXamlElement typelessXamlElement = ParseProxy();
			if (num == 1)
			{
				ownerElement.ElementPropertyValues.Add(key, typelessXamlElement);
			}
			else if (num > 1)
			{
				object obj = ownerElement.ElementPropertyValues[key];
				if (!(obj is Collection<TypelessXamlElement> collection))
				{
					Collection<TypelessXamlElement> collection2 = new Collection<TypelessXamlElement>();
					collection2.Add(obj as TypelessXamlElement);
					collection2.Add(typelessXamlElement);
					ownerElement.ElementPropertyValues[key] = collection2;
				}
				else
				{
					collection.Add(typelessXamlElement);
				}
			}
		}
	}

	private void PostProcessMarkupExtension(MarkupExtension me)
	{
		if (Enumerable.Contains(me.Name, ':'))
		{
			string[] array = me.Name.Split(new char[1] { ':' });
			me.NamespacePrefixes[array[0]] = _reader.LookupNamespace(array[0]);
			me.Name = array[1];
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (string key in me.Properties.Keys)
		{
			if (Enumerable.Contains(key, ':'))
			{
				string[] array2 = key.Split(new char[1] { ':' });
				string prefix = array2[0];
				me.NamespacePrefixes[array2[1]] = _reader.LookupNamespace(prefix);
				dictionary.Add(key, array2[1]);
			}
			if (me.Properties[key] is MarkupExtension)
			{
				PostProcessMarkupExtension(me.Properties[key] as MarkupExtension);
			}
		}
		foreach (string key2 in dictionary.Keys)
		{
			me.Properties.Add(dictionary[key2], me.Properties[key2]);
			me.Properties.Remove(key2);
		}
	}
}
