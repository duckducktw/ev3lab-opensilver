using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Xml;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Typeless", Justification = "TODO")]
public class TypelessXamlModelGenerator
{
	private XmlWriter _writer;

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private Dictionary<string, string> _usedPrefixes = new Dictionary<string, string>();

	public TypelessXamlModelGenerator(XmlWriter writer)
	{
		_writer = writer;
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public void GenerateXaml(TypelessXamlElement rootElement)
	{
		_writer.WriteStartElement(rootElement.ParsedType.Name, rootElement.ParsedType.Namespace);
		foreach (KeyValuePair<NameWithNamespace, object> attributePropertyValue in rootElement.AttributePropertyValues)
		{
			_writer.WriteAttributeString(attributePropertyValue.Key.Name, attributePropertyValue.Key.Namespace, attributePropertyValue.Value.ToString());
		}
		foreach (KeyValuePair<NameWithNamespace, object> elementPropertyValue in rootElement.ElementPropertyValues)
		{
			object value = elementPropertyValue.Value;
			string localName = (Enumerable.Contains(elementPropertyValue.Key.Name, '.') ? elementPropertyValue.Key.Name : (rootElement.ParsedType.Name + "." + elementPropertyValue.Key.Name));
			if (!string.IsNullOrEmpty(elementPropertyValue.Key.Namespace))
			{
				_writer.WriteStartElement(localName, elementPropertyValue.Key.Namespace);
				if (value is string)
				{
					_writer.WriteValue(value as string);
				}
				else if (value is TypelessXamlElement)
				{
					GenerateXaml(value as TypelessXamlElement);
				}
				else if (value is Collection<TypelessXamlElement>)
				{
					foreach (TypelessXamlElement item in value as Collection<TypelessXamlElement>)
					{
						GenerateXaml(item);
					}
				}
				_writer.WriteEndElement();
				continue;
			}
			throw new InvalidOperationException("to be generated correctly, property must have a valid namespace");
		}
		foreach (object contentObject in rootElement.ContentObjects)
		{
			if (contentObject is string)
			{
				_writer.WriteValue(contentObject as string);
			}
			else if (contentObject is TypelessXamlElement)
			{
				GenerateXaml(contentObject as TypelessXamlElement);
			}
		}
		_writer.WriteEndElement();
	}
}
