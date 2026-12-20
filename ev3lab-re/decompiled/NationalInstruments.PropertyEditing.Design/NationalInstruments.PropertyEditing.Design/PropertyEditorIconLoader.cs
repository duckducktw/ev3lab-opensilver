using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Xml;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.PropertyEditing.Design;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal static class PropertyEditorIconLoader
{
	private const string PairElementName = "TypeIconPair";

	public static void RegisterIcons(PropertyEditorIconRegistry registry, IPropertyEditorIconLoader loader)
	{
		Stream propertyEditorIconStream = loader.GetPropertyEditorIconStream();
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.IgnoreComments = true;
		xmlReaderSettings.IgnoreWhitespace = true;
		xmlReaderSettings.IgnoreProcessingInstructions = true;
		using XmlReader reader = XmlReader.Create(propertyEditorIconStream, xmlReaderSettings);
		ReadXmlResource(reader, registry);
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "wedon'twantthistocrashus")]
	private static void ReadXmlResource(XmlReader reader, PropertyEditorIconRegistry registry)
	{
		try
		{
			if (reader.MoveToContent() == XmlNodeType.Element && reader.Name == "PropertyEditorIcons")
			{
				ReadIcons(reader, registry);
				return;
			}
			throw new XmlException("unknown document");
		}
		catch
		{
		}
	}

	private static void ReadIcons(XmlReader reader, PropertyEditorIconRegistry registry)
	{
		while (reader.Read())
		{
			switch (reader.NodeType)
			{
			case XmlNodeType.Element:
				ReadElement(reader, registry);
				break;
			case XmlNodeType.EndElement:
				return;
			}
		}
	}

	private static void ReadElement(XmlReader reader, PropertyEditorIconRegistry registry)
	{
		if (reader.Name == "TypeIcons")
		{
			ReadTypeIcons(reader, registry);
			return;
		}
		if (reader.Name == "MultiSelectIcon")
		{
			ReadMultiSelectIcon(reader, registry);
			return;
		}
		if (reader.Name == "DefaultIcon")
		{
			ReadDefaultIcon(reader, registry);
			return;
		}
		throw new XmlException("unknown document");
	}

	private static void ReadTypeIcons(XmlReader reader, PropertyEditorIconRegistry registry)
	{
		ReadPairs(reader, registry);
	}

	private static void ReadMultiSelectIcon(XmlReader reader, PropertyEditorIconRegistry registry)
	{
		Uri multiSelectImageUri = ReadImagePath(reader);
		registry.MultiSelectImageUri = multiSelectImageUri;
	}

	private static void ReadDefaultIcon(XmlReader reader, PropertyEditorIconRegistry registry)
	{
		Uri defaultImageUri = ReadImagePath(reader);
		registry.DefaultImageUri = defaultImageUri;
	}

	private static void ReadPairs(XmlReader reader, PropertyEditorIconRegistry registry)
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
			ReadTypeIconPair(reader, registry);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "TypeIconPairgot", Justification = "TODO")]
	private static void ReadTypeIconPair(XmlReader reader, PropertyEditorIconRegistry registry)
	{
		if (reader.Name != "TypeIconPair")
		{
			throw new XmlException("Expected TypeIconPairgot " + reader.Name);
		}
		try
		{
			Type type = ReadType(reader);
			Uri imageUri = ReadImagePath(reader);
			registry.AddIconForType(type, imageUri);
		}
		catch (ArgumentException)
		{
		}
		catch (UriFormatException)
		{
		}
		catch (BadImageFormatException)
		{
		}
		catch (FileLoadException)
		{
		}
		catch (FileNotFoundException)
		{
		}
		catch (TypeLoadException)
		{
		}
	}

	private static bool TryGetTypeAndNamespace(string typeString, out string xmlNameSpacePrefix, out string typeName)
	{
		xmlNameSpacePrefix = null;
		typeName = null;
		string[] array = typeString.Split(new char[1] { ':' });
		if (array.Length != 2)
		{
			return false;
		}
		xmlNameSpacePrefix = array[0];
		typeName = array[1];
		return true;
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "typeString", Justification = "TODO")]
	private static Type ReadType(XmlReader reader)
	{
		string attribute = reader.GetAttribute("Type");
		if (attribute == null)
		{
			throw new ArgumentException("expected an attribute Type, didn't find it");
		}
		if (!TryGetTypeAndNamespace(attribute, out var xmlNameSpacePrefix, out var typeName))
		{
			throw new TypeLoadException("couldn't parse typeString, expect ns:type, got " + attribute);
		}
		string text = reader.LookupNamespace(xmlNameSpacePrefix);
		if (text == null)
		{
			throw new TypeLoadException("couldn't resolve namespace prefix" + xmlNameSpacePrefix + " read from " + attribute);
		}
		Type type = XamlHelpers.ResolveType(typeName, text);
		if ((object)type == null)
		{
			throw new TypeLoadException("couldn't resolve type " + text + ":" + typeName + " read from " + attribute);
		}
		return type;
	}

	private static Uri ReadImagePath(XmlReader reader)
	{
		string attribute = reader.GetAttribute("ImagePath");
		return new Uri(attribute, UriKind.RelativeOrAbsolute);
	}
}
