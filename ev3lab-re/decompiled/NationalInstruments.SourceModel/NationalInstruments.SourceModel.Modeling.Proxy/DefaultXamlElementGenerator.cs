using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Markup;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

[ExportMetadata("GeneratedType", typeof(XamlElement))]
[Export(typeof(IXamlElementGenerator))]
[Export(typeof(DefaultXamlElementGenerator))]
public class DefaultXamlElementGenerator : IXamlElementGenerator
{
	private static string _xamlNamespace = "http://schemas.microsoft.com/winfx/2006/xaml";

	public void GenerateXamlElement(XamlModelGenerator generator, XamlElement xamlElement, XamlGeneratingHints hints)
	{
		if (xamlElement == null || xamlElement.NoSave)
		{
			return;
		}
		xamlElement.GetTypeInfo(hints);
		WriteElementStartTag(xamlElement, hints, generator);
		WriteNameAttributes(xamlElement, hints, generator);
		Collection<XamlElement> collection = new Collection<XamlElement>();
		List<XamlElementPropertyInfo> propertyElementQueue = new List<XamlElementPropertyInfo>();
		WriteAttributesAndEnqueuePropertyElements(xamlElement, hints, generator, propertyElementQueue);
		WritePropertyElements(xamlElement, hints, generator, propertyElementQueue, collection);
		foreach (XamlElement child in xamlElement.Children)
		{
			if (!collection.Contains(child))
			{
				generator.GenerateXamlElement(child, hints & ~XamlGeneratingHints.WriteDescendantNamespaces);
				collection.Add(child);
			}
		}
		generator.XmlWriter.WriteEndElement();
		if ((hints & XamlGeneratingHints.ForDesigntimeTemplate) != 0 && xamlElement.RequiresEditTimePresenter(xamlElement.ReflectedType))
		{
			generator.XmlWriter.WriteEndElement();
		}
	}

	public static void WriteNameAttributes(XamlElement xamlElement, XamlGeneratingHints hints, XamlModelGenerator generator)
	{
		string ns = "NationalInstruments.Designer";
		XamlGeneratorOption xamlGeneratorOption = (((hints & XamlGeneratingHints.DesignTime) == 0) ? XamlGeneratorOption.CompileTime : XamlGeneratorOption.DesignTime);
		if (!string.IsNullOrEmpty(xamlElement.XamlName))
		{
			PropertyFusion propertyFusion = generator.PropertyContext.PropertyFusions.FirstOrDefault((PropertyFusion ps) => ps.Element == xamlElement && ps.PropertyName == "Name");
			PropertyFusion propertyFusion2 = generator.PropertyContext.PropertyFusions.FirstOrDefault((PropertyFusion ps) => ps.Element == xamlElement && ps.PropertyName == "xName");
			string value;
			if (propertyFusion2 != null)
			{
				value = propertyFusion2.PropertyValue;
			}
			else
			{
				value = ((propertyFusion == null) ? xamlElement.XamlName : propertyFusion.PropertyValue);
			}
			generator.XmlWriter.WriteAttributeString(generator.XmlWriter.LookupPrefix(_xamlNamespace) ?? "x", "Name", _xamlNamespace, value);
			if (xamlElement.Name != QualifiedName.Empty && xamlElement.Name.ToString() != xamlElement.XamlName && xamlGeneratorOption == XamlGeneratorOption.DesignTime && (hints & XamlGeneratingHints.ForDesigntimeTemplate) == 0)
			{
				string value2 = ((propertyFusion != null) ? propertyFusion.PropertyValue : xamlElement.Name.ToEncodedString());
				generator.XmlWriter.WriteAttributeString(generator.XmlWriter.LookupPrefix(ns) ?? "ni", "Name", ns, value2);
			}
		}
		if (xamlElement.Key != null)
		{
			generator.XmlWriter.WriteAttributeString(generator.XmlWriter.LookupPrefix(_xamlNamespace) ?? "x", "Key", _xamlNamespace, xamlElement.Key);
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public static void WritePropertyElements(XamlElement xamlElement, XamlGeneratingHints hints, XamlModelGenerator generator, List<XamlElementPropertyInfo> propertyElementQueue, Collection<XamlElement> generatedElements)
	{
		XamlElementTypeInfo typeInfo = xamlElement.GetTypeInfo(hints);
		string text = null;
		object[] customAttributes = typeInfo.ElementType.GetCustomAttributes(typeof(ContentPropertyAttribute), inherit: true);
		if (customAttributes.Any())
		{
			object obj = customAttributes[0];
			text = ((ContentPropertyAttribute)((obj is ContentPropertyAttribute) ? obj : null)).Name;
		}
		foreach (XamlElementPropertyInfo item in propertyElementQueue.OrderBy((XamlElementPropertyInfo i) => xamlElement.PropertyWeight(i.PropertyIdentifier)))
		{
			if (item.PropertyIdentifier.Name == text && xamlElement.Children.Count > 0)
			{
				continue;
			}
			if (item.Value is ResourceDictionary)
			{
				object value = item.Value;
				if (((ResourceDictionary)((value is ResourceDictionary) ? value : null)).Count == 0)
				{
					continue;
				}
			}
			if ((!(item.Value is ResourceDictionaryModelElement) || (item.Value as ResourceDictionaryModelElement).Count != 0 || (item.Value as XamlElement).PropertyEnumerator(hints).Any()) && (!(item.Value is ListModelElement) || (item.Value as ListModelElement).Count != 0))
			{
				if (item.Value is XamlElement)
				{
					generatedElements.Add(item.Value as XamlElement);
				}
				WritePropertyElement(item, xamlElement, generator, hints);
			}
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public static void WriteAttributesAndEnqueuePropertyElements(XamlElement xamlElement, XamlGeneratingHints hints, XamlModelGenerator generator, List<XamlElementPropertyInfo> propertyElementQueue)
	{
		XamlGeneratorOption xamlGeneratorOption = (((hints & XamlGeneratingHints.DesignTime) == 0) ? XamlGeneratorOption.CompileTime : XamlGeneratorOption.DesignTime);
		XamlElementTypeInfo typeInfo = xamlElement.GetTypeInfo(hints);
		foreach (XamlElementPropertyInfo item in from i in xamlElement.PropertyEnumerator(hints)
			orderby xamlElement.PropertyWeight(i.PropertyIdentifier)
			select i)
		{
			PropertyIdentifier propertyIdentifier = item.PropertyIdentifier;
			XamlUsage xamlUsage = propertyIdentifier.GetPropertyUsage(xamlElement.ReflectedType, favorDependencyProperty: true)?.XamlUsage ?? item.PropertyXamlUsage;
			if ((xamlGeneratorOption != XamlGeneratorOption.DesignTime || xamlUsage.AllowedAtDesign()) && (xamlGeneratorOption != XamlGeneratorOption.CompileTime || xamlUsage.AllowedAtCompile()) && !XamlModelGenerator.FilterProperty(typeInfo.ElementType, item.PropertyIdentifier, xamlGeneratorOption))
			{
				if (item.Value is MarkupExtension)
				{
					WriteProperty(generator, xamlElement, item.PropertyIdentifier, typeInfo.ElementNamespace, item.Value.ToString());
				}
				else if (item.Value is XamlElement)
				{
					propertyElementQueue.Add(item);
				}
				else if (!WritePropertyAttribute(generator, xamlElement, hints, item))
				{
					propertyElementQueue.Add(item);
				}
			}
		}
	}

	public static void WriteElementStartTag(XamlElement xamlElement, XamlGeneratingHints hints, XamlModelGenerator generator)
	{
		XamlGeneratorOption option = hints.OptionFromHints();
		XamlElementTypeInfo typeInfo = xamlElement.GetTypeInfo(hints);
		XamlNamespaceVisitor xamlNamespaceVisitor = new XamlNamespaceVisitor(option);
		bool flag = (hints & XamlGeneratingHints.WriteDescendantNamespaces) != 0;
		string text;
		if (flag)
		{
			xamlElement.AcceptVisitor(xamlNamespaceVisitor);
			foreach (string @namespace in xamlNamespaceVisitor.Namespaces)
			{
				if (!string.IsNullOrEmpty(@namespace))
				{
					generator.MakePrefix(@namespace);
				}
			}
			text = generator.MakePrefix(typeInfo.ElementNamespace);
		}
		else
		{
			text = generator.XmlWriter.LookupPrefix(typeInfo.ElementNamespace);
		}
		if ((hints & XamlGeneratingHints.ForDesigntimeTemplate) != 0 && xamlElement.RequiresEditTimePresenter(xamlElement.ReflectedType))
		{
			generator.XmlWriter.WriteStartElement(xamlElement.EditingPresenterXAMLName);
		}
		generator.XmlWriter.WriteStartElement(text ?? "local", typeInfo.ElementName, typeInfo.ElementNamespace);
		if (!flag)
		{
			return;
		}
		generator.XmlWriter.WriteAttributeString("xmlns", "http://schemas.microsoft.com/winfx/2006/xaml/presentation");
		foreach (string namespace2 in xamlNamespaceVisitor.Namespaces)
		{
			if (!string.IsNullOrEmpty(namespace2))
			{
				generator.XmlWriter.WriteAttributeString("xmlns", generator.MakePrefix(namespace2), null, namespace2);
			}
		}
	}

	private static void WriteProperty(XamlModelGenerator generator, XamlElement xamlElement, PropertyIdentifier identifier, string elementNamespace, string value)
	{
		PropertyFusion propertyFusion = generator.PropertyContext.PropertyFusions.FirstOrDefault((PropertyFusion ps) => ps.PropertyName == identifier.ToString() && ps.Element == xamlElement);
		if (propertyFusion != null)
		{
			value = propertyFusion.PropertyValue;
		}
		if ((object)identifier.AttachedType == null)
		{
			generator.XmlWriter.WriteAttributeString(identifier.Name, value);
			return;
		}
		string xmlnsFromType = ReflectionHelpers.GetXmlnsFromType(identifier.AttachedType);
		string text = generator.XmlWriter.LookupPrefix(xmlnsFromType);
		if (string.IsNullOrEmpty(text) && xmlnsFromType != elementNamespace)
		{
			text = generator.MakePrefix(xmlnsFromType);
		}
		if (text == null || !string.IsNullOrEmpty(text))
		{
			generator.XmlWriter.WriteAttributeString(text, identifier.ToString(), xmlnsFromType, value);
		}
		else
		{
			generator.XmlWriter.WriteAttributeString(identifier.ToString(), value);
		}
	}

	public static void WritePropertyElement(XamlElementPropertyInfo info, XamlElement xamlElement, XamlModelGenerator generator, XamlGeneratingHints hints)
	{
		XamlGeneratingHints hints2 = (hints & ~XamlGeneratingHints.WriteDescendantNamespaces) | XamlGeneratingHints.WriteInline;
		XamlElementTypeInfo typeInfo = xamlElement.GetTypeInfo(hints2);
		string text = generator.MakePrefix(typeInfo.ElementNamespace);
		if ((object)info.PropertyIdentifier.AttachedType == null)
		{
			generator.XmlWriter.WriteStartElement(text ?? "local", typeInfo.ElementName + "." + info.PropertyIdentifier.Name, typeInfo.ElementNamespace);
		}
		else
		{
			generator.XmlWriter.WriteStartElement(info.PropertyIdentifier.ToString(), ReflectionHelpers.GetXmlnsFromType(info.PropertyIdentifier.AttachedType));
		}
		if (info.Value is DataTemplate)
		{
			generator.GenerateXamlElement(xamlElement.GetReferenceProperty(info.PropertyIdentifier), hints2);
		}
		else if (info.Value is ResourceDictionaryModelElement)
		{
			ResourceDictionaryModelElement xamlElement2 = xamlElement.GetReferenceProperty(info.PropertyIdentifier) as ResourceDictionaryModelElement;
			generator.GenerateXamlElement(xamlElement2, hints2);
		}
		else if (info.Value is XamlElement)
		{
			generator.GenerateXamlElement(info.Value as XamlElement, hints2);
		}
		else if (info.Value is string)
		{
			generator.XmlWriter.WriteStartElement("String", "clr-namespace:System;assembly=mscorlib");
			generator.XmlWriter.WriteAttributeString("xml", "space", "http://www.w3.org/XML/1998/namespace", "preserve");
			generator.XmlWriter.WriteString((string)info.Value);
			generator.XmlWriter.WriteEndElement();
		}
		else
		{
			generator.WriteObject(info.Value);
		}
		generator.XmlWriter.WriteEndElement();
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public static bool WritePropertyAttribute(XamlModelGenerator generator, XamlElement xamlElement, XamlGeneratingHints hints, XamlElementPropertyInfo info)
	{
		XamlGeneratorOption option = (((hints & XamlGeneratingHints.DesignTime) == 0) ? XamlGeneratorOption.CompileTime : XamlGeneratorOption.DesignTime);
		XamlElementTypeInfo typeInfo = xamlElement.GetTypeInfo(hints);
		PropertyIdentifier propertyIdentifier = info.PropertyIdentifier;
		string stringValue = null;
		object propertyObject = propertyIdentifier.GetPropertyObject(typeInfo.ElementType, favorDependencyProperty: false);
		bool flag = false;
		if (info.Value is Type && XamlModelGenerator.XTypeMarkupSupported(XamlModelGenerator.Platform, option))
		{
			stringValue = generator.Serialize(info.Value);
			flag = true;
		}
		else if (propertyObject is PropertyInfo)
		{
			flag = TrySerializeWithTypeConverter(propertyObject as PropertyInfo, info.Value, out stringValue);
		}
		if (!flag && generator.CanSerialize(info.Value))
		{
			stringValue = generator.Serialize(info.Value);
			flag = true;
		}
		if (flag && !Enumerable.Contains(stringValue, '\n') && !Enumerable.Contains(stringValue, '\r'))
		{
			WriteProperty(generator, xamlElement, info.PropertyIdentifier, typeInfo.ElementNamespace, stringValue);
			return true;
		}
		return false;
	}

	private static bool TrySerializeWithTypeConverter(PropertyInfo propertyInfo, object value, out string stringValue)
	{
		TypeConverterAttribute typeConverterAttribute = null;
		if ((object)propertyInfo != null)
		{
			typeConverterAttribute = ReflectionHelpers.GetTypeConverterAttributeForProperty(propertyInfo);
			if (typeConverterAttribute == null && value != null)
			{
				typeConverterAttribute = ReflectionHelpers.GetTypeConverterAttributeForType(propertyInfo.PropertyType);
			}
		}
		if (typeConverterAttribute != null)
		{
			Type type = Type.GetType(typeConverterAttribute.ConverterTypeName);
			TypeConverter typeConverter = Activator.CreateInstance(type) as TypeConverter;
			if (typeConverter.CanConvertTo(typeof(string)))
			{
				try
				{
					stringValue = typeConverter.ConvertToString(value);
					return true;
				}
				catch (NotSupportedException)
				{
				}
			}
		}
		stringValue = null;
		return false;
	}
}
