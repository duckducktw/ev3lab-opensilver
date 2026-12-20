using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using NationalInstruments.Composition;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.Modeling.Proxy.TypeConverters;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

[Export(typeof(TypelessToPureModelVisitor))]
[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Typeless", Justification = "TODO")]
[PartCreationPolicy(CreationPolicy.Shared)]
public class TypelessToPureModelVisitor : IPartImportsSatisfiedNotification
{
	private struct DeferredPropertySetInfo
	{
		[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF004:InstanceFieldsArePrefixedWithUnderscore", Justification = "TODO")]
		internal XamlElement Element;

		[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF004:InstanceFieldsArePrefixedWithUnderscore", Justification = "TODO")]
		internal PropertyIdentifier Identifier;

		[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF004:InstanceFieldsArePrefixedWithUnderscore", Justification = "TODO")]
		internal object Value;
	}

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private Collection<string> _ignorableNamespaces = new Collection<string>();

	private XamlElementFactory _factory;

	[Import]
	public ICompositionHost Host { get; set; }

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	[ImportMany(typeof(IPropertyValidator))]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Validators", Justification = "TODO")]
	public IEnumerable<Lazy<IPropertyValidator, IPropertyValidatorMetadata>> PropertyValidators { get; set; }

	public XamlElement TopLevelProxy { get; set; }

	public MergeNameResolver Resolver { get; set; }

	[ImportMany]
	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public IEnumerable<Lazy<TypeConverter, ITypeConverterMetadata>> TypeConverters { get; set; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Typeless", Justification = "TODO")]
	public XamlElement TransformTypelessRoot(TypelessXamlElement rootElement)
	{
		Collection<DeferredPropertySetInfo> collection = new Collection<DeferredPropertySetInfo>();
		XamlElement result = TransformTypelessElement(rootElement, collection);
		ResolveDeferredProperties(collection);
		return result;
	}

	private XamlElement TransformTypelessElement(TypelessXamlElement element, Collection<DeferredPropertySetInfo> deferredProperties)
	{
		CleanupUniversalProperties(element);
		PropertyValidators.FirstOrDefault((Lazy<IPropertyValidator, IPropertyValidatorMetadata> lazy) => lazy.Metadata.ElementName == element.ParsedType.Name && lazy.Metadata.ElementNamespace == element.ParsedType.Namespace)?.Value.ValidateProperties(element);
		if (element.ParsedType.Name == "StaticResource")
		{
			return TransformStaticResourceElement(element);
		}
		Type type = XamlHelpers.ResolveType(element.ParsedType.Name, element.ParsedType.Namespace);
		XamlElement xamlElement;
		if (TopLevelProxy == null)
		{
			if ((object)type == typeof(DataTemplate))
			{
				return TransformDataTemplate(element, deferredProperties);
			}
			if ((object)type != null)
			{
				if (type.IsPrimitive || (object)type == typeof(string))
				{
					return TransformPrimitive(element, type);
				}
				xamlElement = _factory.FromType(type, createProxiedObject: false, postInitialize: false, new object[0]);
			}
			else
			{
				xamlElement = _factory.FromType(typeof(UnknownControl), createProxiedObject: false, postInitialize: false, new object[0]);
				(xamlElement as UnknownXamlElement).ElementName = element.ParsedType.Name;
				(xamlElement as UnknownXamlElement).ElementNamespace = element.ParsedType.Namespace;
			}
		}
		else
		{
			if ((object)type == null || !TopLevelProxy.ReflectedType.IsAssignableFrom(type))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, "The type of TopLevelProxy, {0}, does not match the parsed top-level type, {1}.", new object[2]
				{
					TopLevelProxy.ReflectedType.Name,
					((object)type != null) ? type.Name : element.ParsedType.Name
				}));
			}
			xamlElement = TopLevelProxy;
			TopLevelProxy = null;
		}
		foreach (Message message in element.Messages)
		{
			xamlElement.Messages.Add(new Message(xamlElement, message.Severity, message.Category, message.Code, message.Arguments));
		}
		string text = null;
		string text2 = null;
		foreach (KeyValuePair<NameWithNamespace, object> attributePropertyValue in element.AttributePropertyValues)
		{
			PropertyIdentifier identifier = XamlHelpers.MakePropertyIdentifier(attributePropertyValue.Key.Name, attributePropertyValue.Key.Namespace, xamlElement.ReflectedType);
			if (attributePropertyValue.Key.Namespace == "http://schemas.microsoft.com/winfx/2006/xaml")
			{
				if (attributePropertyValue.Key.Name == "Name" && attributePropertyValue.Value is string)
				{
					text = (string)attributePropertyValue.Value;
				}
				else if (attributePropertyValue.Key.Name == "Key" && attributePropertyValue.Value is string)
				{
					xamlElement.Key = attributePropertyValue.Value as string;
				}
			}
			else if (attributePropertyValue.Key.Name == "Name" && attributePropertyValue.Key.Namespace == "NationalInstruments.Designer")
			{
				text2 = (string)attributePropertyValue.Value;
			}
			else if (attributePropertyValue.Value is string)
			{
				SetPropertyFromString(xamlElement, identifier, attributePropertyValue.Value as string, isTextContent: false);
			}
			else if (attributePropertyValue.Value is MarkupExtension)
			{
				SetPropertyFromMarkupExtension(xamlElement, attributePropertyValue.Key, attributePropertyValue.Value as MarkupExtension, deferredProperties);
			}
		}
		if (text != null)
		{
			xamlElement.SetQualifiedName(QualifiedName.Parse(text2 ?? text));
			xamlElement.SetXamlName(text);
		}
		else if (text2 != null)
		{
			xamlElement.Name = QualifiedName.Parse(text2);
		}
		foreach (KeyValuePair<NameWithNamespace, object> elementPropertyValue in element.ElementPropertyValues)
		{
			PropertyIdentifier propertyIdentifier = XamlHelpers.MakePropertyIdentifier(elementPropertyValue.Key.Name, elementPropertyValue.Key.Namespace, xamlElement.ReflectedType);
			if (elementPropertyValue.Value is string)
			{
				SetPropertyFromString(xamlElement, propertyIdentifier, elementPropertyValue.Value as string, isTextContent: false);
			}
			else if (elementPropertyValue.Value is TypelessXamlElement)
			{
				XamlElement xamlElement2 = TransformTypelessElement(elementPropertyValue.Value as TypelessXamlElement, deferredProperties);
				Type propertyType = xamlElement.GetPropertyType(propertyIdentifier);
				if ((object)xamlElement2.ReflectedType != null)
				{
					if (xamlElement2.ReflectedType.IsPrimitive || (object)xamlElement2.ReflectedType == typeof(string))
					{
						object proxiedElement = xamlElement2.ProxiedEntries.First().ProxiedElement;
						xamlElement.SetValueProperty(propertyIdentifier, proxiedElement, useTransactions: false);
					}
					else if (propertyType.IsListType() && !propertyType.IsAssignableFrom(xamlElement2.ReflectedType))
					{
						ListModelElement listModelElement = _factory.FromType(propertyType, createProxiedObject: false, new object[0]) as ListModelElement;
						TryAppendToProperty(listModelElement, xamlElement2);
						xamlElement.SetValueProperty(propertyIdentifier, listModelElement, useTransactions: false);
					}
					else if (propertyType.IsDictionaryType() && !propertyType.IsAssignableFrom(xamlElement2.ReflectedType))
					{
						DictionaryModelElement dictionaryModelElement = _factory.FromType(propertyType, createProxiedObject: false, new object[0]) as DictionaryModelElement;
						TryAppendToProperty(dictionaryModelElement, xamlElement2);
						xamlElement.SetValueProperty(propertyIdentifier, dictionaryModelElement, useTransactions: false);
					}
					else
					{
						xamlElement.SetValueProperty(propertyIdentifier, xamlElement2, useTransactions: false);
					}
				}
				else if (propertyType.IsListType() && !propertyType.IsAssignableFrom(xamlElement2.ReflectedType))
				{
					ListModelElement listModelElement2 = _factory.FromType(propertyType, createProxiedObject: false, new object[0]) as ListModelElement;
					TryAppendToProperty(listModelElement2, xamlElement2);
					xamlElement.SetValueProperty(propertyIdentifier, listModelElement2, useTransactions: false);
				}
				else if (propertyType.IsDictionaryType() && !propertyType.IsAssignableFrom(xamlElement2.ReflectedType))
				{
					DictionaryModelElement dictionaryModelElement2 = _factory.FromType(propertyType, createProxiedObject: false, new object[0]) as DictionaryModelElement;
					TryAppendToProperty(dictionaryModelElement2, xamlElement2);
					xamlElement.SetValueProperty(propertyIdentifier, dictionaryModelElement2, useTransactions: false);
				}
				else
				{
					xamlElement.SetValueProperty(propertyIdentifier, xamlElement2, useTransactions: false);
				}
			}
			else
			{
				if (!(elementPropertyValue.Value is Collection<TypelessXamlElement>))
				{
					continue;
				}
				Collection<TypelessXamlElement> collection = elementPropertyValue.Value as Collection<TypelessXamlElement>;
				Type propertyType2 = xamlElement.GetPropertyType(propertyIdentifier);
				XamlElement xamlElement3 = _factory.FromType(propertyType2, createProxiedObject: false, postInitialize: false, new object[0]);
				if (xamlElement3 is ListModelElement)
				{
					foreach (TypelessXamlElement item2 in collection)
					{
						XamlElement item = TransformTypelessElement(item2, deferredProperties);
						(xamlElement3 as ListModelElement).Add(item);
					}
				}
				else if (xamlElement3 is DictionaryModelElement)
				{
					foreach (TypelessXamlElement item3 in collection)
					{
						XamlElement xamlElement4 = TransformTypelessElement(item3, deferredProperties);
						(xamlElement3 as DictionaryModelElement).Add(xamlElement4.Key, xamlElement4);
					}
				}
				xamlElement.SetValueProperty(propertyIdentifier, xamlElement3, useTransactions: false);
			}
		}
		foreach (object contentObject in element.ContentObjects)
		{
			TransformContentElement(xamlElement, contentObject, deferredProperties);
		}
		return xamlElement;
	}

	private XamlElement TransformStaticResourceElement(TypelessXamlElement element)
	{
		KeyValuePair<NameWithNamespace, object> keyValuePair = element.AttributePropertyValues.FirstOrDefault((KeyValuePair<NameWithNamespace, object> kvp) => kvp.Key.Name == "ResourceKey");
		if (keyValuePair.Key != null && keyValuePair.Key.Name == "ResourceKey" && keyValuePair.Value is string)
		{
			return _factory.CreateStaticResourceModel(keyValuePair.Value as string);
		}
		return null;
	}

	private void TransformContentElement(XamlElement xamlElement, object contentElement, Collection<DeferredPropertySetInfo> deferredProperties)
	{
		object[] customAttributes = xamlElement.ReflectedType.GetCustomAttributes(typeof(ContentPropertyAttribute), inherit: true);
		if (customAttributes != null && customAttributes.Any())
		{
			object obj = customAttributes[0];
			ContentPropertyAttribute val = (ContentPropertyAttribute)((obj is ContentPropertyAttribute) ? obj : null);
			PropertyIdentifier propertyIdentifier = new PropertyIdentifier(val.Name, null);
			if (contentElement is TypelessXamlElement)
			{
				XamlElement xamlElement2 = TransformTypelessElement(contentElement as TypelessXamlElement, deferredProperties);
				xamlElement.Children.Add(xamlElement2);
				if (val.Name != "Children" || (object)xamlElement.ReflectedType == typeof(TransformGroup) || (object)xamlElement.ReflectedType == typeof(Storyboard))
				{
					Type propertyType = xamlElement.GetPropertyType(propertyIdentifier);
					if (typeof(IList).IsAssignableFrom(propertyType) || typeof(IDictionary).IsAssignableFrom(propertyType))
					{
						XamlElement referenceProperty = xamlElement.GetReferenceProperty(propertyIdentifier, createIfNotExists: true);
						TryAppendToProperty(referenceProperty, xamlElement2);
					}
					else
					{
						xamlElement.SetValueProperty(propertyIdentifier, xamlElement2, useTransactions: false);
					}
				}
			}
			else if (contentElement is string)
			{
				xamlElement.SetValueProperty(propertyIdentifier, contentElement, useTransactions: false);
			}
		}
		else
		{
			xamlElement.Messages.Add(new Message(xamlElement, MessageSeverity.Warning, "XAMLParse", 2, xamlElement.ReceivedType.ToString()));
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	internal bool TryAppendToProperty(XamlElement property, XamlElement toAdd)
	{
		if (property is ListModelElement)
		{
			(property as ListModelElement).Add(toAdd);
			return true;
		}
		if (property is DictionaryModelElement)
		{
			if (string.IsNullOrEmpty(toAdd.Key))
			{
				toAdd.Messages.Add(new Message(toAdd, MessageSeverity.Warning, "XAMLParse", 3, toAdd.ReflectedType.Name));
				toAdd.Key = toAdd.GetHashCode().ToString(CultureInfo.InvariantCulture);
			}
			(property as DictionaryModelElement).Add(toAdd.Key, toAdd);
			return true;
		}
		return false;
	}

	private XamlElement TransformDataTemplate(TypelessXamlElement dataTemplate, Collection<DeferredPropertySetInfo> deferredProperties)
	{
		DataTemplateProxy dataTemplateProxy = _factory.FromType(typeof(DataTemplate), createProxiedObject: false, postInitialize: false, new object[0]) as DataTemplateProxy;
		if (dataTemplate.ContentObjects.Any())
		{
			XamlElement visualTree = TransformTypelessElement(dataTemplate.ContentObjects[0] as TypelessXamlElement, deferredProperties);
			dataTemplateProxy.VisualTree = visualTree;
		}
		return dataTemplateProxy;
	}

	private XamlElement TransformPrimitive(TypelessXamlElement primitiveElement, Type primitiveType)
	{
		XamlElement result = null;
		if (primitiveElement.ContentObjects.Any())
		{
			if (primitiveElement.ContentObjects[0] is string value)
			{
				object o = Convert.ChangeType(value, primitiveType, CultureInfo.InvariantCulture);
				result = _factory.CreateModelElement(o);
			}
		}
		else
		{
			object o2 = (((object)primitiveType != typeof(string)) ? Activator.CreateInstance(primitiveType) : string.Empty);
			result = _factory.CreateModelElement(o2);
		}
		return result;
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "WewanttobeabletohandleanyexceptionfromaTypeConverter.")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "isTextContent", Justification = "TODO")]
	private void SetPropertyFromString(XamlElement xamlElement, PropertyIdentifier identifier, string value, bool isTextContent)
	{
		Type typeConverterType = identifier.GetTypeConverterType(xamlElement.ReflectedType);
		if ((object)typeConverterType != null)
		{
			TypeConverter typeConverter = Activator.CreateInstance(typeConverterType) as TypeConverter;
			if (typeConverter.CanConvertFrom(typeof(string)))
			{
				try
				{
					object value2 = typeConverter.ConvertFromString(value);
					xamlElement.SetValueProperty(identifier, value2, useTransactions: false);
					return;
				}
				catch (Exception ex)
				{
					xamlElement.Messages.Add(new Message(xamlElement, MessageSeverity.Error, "XAMLParse", 6, value, identifier.ToString(), ex.Message));
				}
			}
		}
		Type propertyType = xamlElement.GetPropertyType(identifier);
		int result;
		double result2;
		bool result3;
		if ((object)propertyType != null)
		{
			object value3 = (((object)propertyType != typeof(Type)) ? ConvertValue(value, propertyType) : value);
			xamlElement.SetValueProperty(identifier, value3, useTransactions: false);
		}
		else if (int.TryParse(value, out result))
		{
			xamlElement.SetValueProperty(identifier, result, useTransactions: false);
		}
		else if (double.TryParse(value, out result2))
		{
			xamlElement.SetValueProperty(identifier, result2, useTransactions: false);
		}
		else if (bool.TryParse(value, out result3))
		{
			xamlElement.SetValueProperty(identifier, result3, useTransactions: false);
		}
		else
		{
			xamlElement.SetValueProperty(identifier, value, useTransactions: false);
		}
	}

	private void SetPropertyFromMarkupExtension(XamlElement xamlElement, NameWithNamespace propertyName, MarkupExtension expr, ICollection<DeferredPropertySetInfo> deferredProperties)
	{
		PropertyIdentifier propertyIdentifier = XamlHelpers.MakePropertyIdentifier(propertyName.Name, propertyName.Namespace, xamlElement.ReflectedType);
		if (expr.Name == "Binding")
		{
			if (Enumerable.Contains(expr.Properties.Keys, "RelativeSource"))
			{
				MarkupExtension markupExtension = expr.Properties["RelativeSource"] as MarkupExtension;
				if (markupExtension != null)
				{
					deferredProperties.Add(new DeferredPropertySetInfo
					{
						Element = xamlElement,
						Identifier = propertyIdentifier,
						Value = markupExtension
					});
				}
			}
			else if (expr.Properties.ContainsKey("ElementName") && expr.Properties["ElementName"] is string)
			{
				xamlElement.SetValueProperty(propertyIdentifier, expr, useTransactions: false);
			}
			else if (Enumerable.Contains(expr.Properties.Keys, "Path") && expr.Properties["Path"] is string)
			{
				xamlElement.SetValueProperty(propertyIdentifier, expr, useTransactions: false);
			}
		}
		else if (expr.Name == "Type")
		{
			string text = expr.Properties.Keys.Single();
			if (!expr.NamespacePrefixes.TryGetValue(text, out var value))
			{
				value = propertyName.Namespace;
			}
			Type value2 = XamlHelpers.ResolveType(text, value);
			xamlElement.SetValueProperty(propertyIdentifier, value2, useTransactions: false);
		}
		else if (expr.Name == "StaticResource")
		{
			deferredProperties.Add(new DeferredPropertySetInfo
			{
				Element = xamlElement,
				Identifier = propertyIdentifier,
				Value = expr
			});
		}
		else if (!(expr.Name == "DynamicResource"))
		{
			if (!(expr.Name == "Null"))
			{
				throw new NotImplementedException(string.Format(CultureInfo.CurrentCulture, "Markup extension type unsupported: {0}", new object[1] { expr.Name }));
			}
			Type propertyType = xamlElement.GetPropertyType(propertyIdentifier);
			if ((object)propertyType == null || !propertyType.IsValueType)
			{
				xamlElement.SetValueProperty(propertyIdentifier, null, useTransactions: false);
			}
		}
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "WeneedtocatchanyexceptionthataTypeConvertermaythrow.")]
	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public object ConvertValue(object input, Type targetType)
	{
		if (targetType.IsInstanceOfType(input))
		{
			return input;
		}
		if (targetType.Name.Contains("Nullable") && targetType.IsGenericType)
		{
			Type targetType2 = targetType.GetGenericArguments()[0];
			return ConvertValue(input, targetType2);
		}
		if (input == null)
		{
			if ((object)targetType == typeof(int))
			{
				return 0;
			}
			if ((object)targetType == typeof(double))
			{
				return 0.0;
			}
			if ((object)targetType == typeof(string))
			{
				return string.Empty;
			}
		}
		if ((object)targetType == typeof(string))
		{
			return input.ToString();
		}
		if (input is string)
		{
			string text = input as string;
			Lazy<TypeConverter, ITypeConverterMetadata> lazy = TypeConverters.FirstOrDefault((Lazy<TypeConverter, ITypeConverterMetadata> i) => (object)i.Metadata.ConvertedType == targetType);
			if (lazy != null)
			{
				if (lazy.Value.CanConvertFrom(null, typeof(string)))
				{
					return lazy.Value.ConvertFrom(null, CultureInfo.InvariantCulture, input);
				}
			}
			else
			{
				if (targetType.IsEnum)
				{
					return Enum.Parse(targetType, text, ignoreCase: false);
				}
				TypeConverterAttribute typeConverterAttributeForType = ReflectionHelpers.GetTypeConverterAttributeForType(targetType);
				if (typeConverterAttributeForType != null)
				{
					Type type = Type.GetType(typeConverterAttributeForType.ConverterTypeName);
					if (Activator.CreateInstance(type) is TypeConverter typeConverter && typeConverter.CanConvertFrom(typeof(string)))
					{
						return typeConverter.ConvertFromString(text);
					}
				}
			}
			if ((object)targetType == typeof(Type))
			{
				switch (input as string)
				{
				case "Int32":
				case "int":
					return typeof(int);
				case "double":
				case "Double":
					return typeof(double);
				case "string":
				case "String":
					return typeof(string);
				case "bool":
				case "Boolean":
					return typeof(bool);
				default:
					return typeof(object);
				}
			}
		}
		return null;
	}

	private void ResolveDeferredProperties(Collection<DeferredPropertySetInfo> deferred)
	{
		foreach (DeferredPropertySetInfo item in deferred)
		{
			if (!(item.Value is MarkupExtension))
			{
				continue;
			}
			MarkupExtension markupExtension = item.Value as MarkupExtension;
			if (markupExtension.Name == "RelativeSource")
			{
				XamlElement xamlElement = null;
				if (Enumerable.Contains(markupExtension.Properties.Keys, "Self"))
				{
					if (item.Element.IsPureModel)
					{
						item.Element.AddProxiedObject();
					}
					xamlElement = item.Element;
				}
				else if (Enumerable.Contains(markupExtension.Properties.Keys, "FindAncestor") && Enumerable.Contains(markupExtension.Properties.Keys, "AncestorType") && markupExtension.Properties["AncestorType"] is MarkupExtension)
				{
					if (Enumerable.Contains(markupExtension.Properties.Keys, "AncestorLevel"))
					{
						throw new NotImplementedException("AncestorLevel qualifier not supported");
					}
					MarkupExtension markupExtension2 = markupExtension.Properties["AncestorType"] as MarkupExtension;
					string text = markupExtension2.Properties.Keys.Single();
					Type t = XamlHelpers.ResolveType(text, markupExtension2.NamespacePrefixes[text]);
					xamlElement = item.Element.GetAncestors().FirstOrDefault((Element e) => t.IsAssignableFrom((e as XamlElement).ReflectedType)) as XamlElement;
				}
				else if (Enumerable.Contains(markupExtension.Properties.Keys, "TemplatedParent") || Enumerable.Contains(markupExtension.Properties.Keys, "PreviousData"))
				{
					throw new NotImplementedException("Qualifier not supported");
				}
				if (xamlElement != null)
				{
					item.Element.SetValueProperty(item.Identifier, xamlElement, useTransactions: false);
				}
			}
			else if (markupExtension.Name == "StaticResource")
			{
				string key = (item.Value as MarkupExtension).Properties.Keys.First();
				item.Element.SetPropertyAsStaticResource(item.Identifier, key, useTransactions: false);
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[Obsolete]
	private void CleanupUniversalProperties(TypelessXamlElement element)
	{
		NameWithNamespace key = new NameWithNamespace("Name", "http://schemas.microsoft.com/winfx/2006/xaml");
		if (element.AttributePropertyValues.TryGetValue(key, out var value) && string.IsNullOrEmpty((string)value))
		{
			element.AttributePropertyValues[key] = element.ParsedType.Name;
		}
		element.RemoveNamedAttribute("DesignerNodeProperties.EditableText");
		element.RemoveNamedAttribute("DesignerNodeProperties.EditableTextPropertyName");
		element.RemoveNamedAttribute("DesignerSurfaceProperties.NeededSize");
		element.RemoveNamedAttribute("DesignerSurfaceProperties.InteractiveReparentableTarget");
		element.RemoveNamedAttribute("DesignerNodeProperties.InteractiveReparentableTarget");
		element.RemoveNamedPropertyElement("DesignerNodeProperties.ControlMapInfo");
		element.RemoveNamedAttribute("DesignerNodeProperties.Reparentable");
		element.RemoveNamedAttribute("DesignerNodeProperties.SelectableTemplate");
		element.RemoveNamedAttribute("DesignerSurfaceProperties.SelectableChildren");
		element.RemoveNamedAttribute("DesignerNodeProperties.Selectable");
		element.RemoveNamedAttribute("DesignerNodeProperties.Resizable");
		element.RemoveNamedAttribute("DesignerNodeProperties.DroppedObject");
		TypelessXamlElement typelessXamlElement = element.ElementPropertyValues.FirstOrDefault((KeyValuePair<NameWithNamespace, object> e) => e.Key.Name.EndsWith("RenderTransform", StringComparison.Ordinal)).Value as TypelessXamlElement;
		if (!(typelessXamlElement != null))
		{
			return;
		}
		foreach (TypelessXamlElement item in typelessXamlElement.ContentObjects.OfType<TypelessXamlElement>())
		{
			KeyValuePair<NameWithNamespace, object>[] array = item.AttributePropertyValues.ToArray();
			for (int num = 0; num < array.Length; num++)
			{
				KeyValuePair<NameWithNamespace, object> keyValuePair = array[num];
				string text = keyValuePair.Key.Name;
				if (text == "Angle")
				{
					text = "RotationAngle";
				}
				if (text == "X" || text == "Y")
				{
					text = "Translate" + text;
				}
				NameWithNamespace key2 = new NameWithNamespace("ControlStateProperties." + text, "clr-namespace:NationalInstruments.LabVIEW.FrontPanelRuntime;assembly=NationalInstruments.LabVIEW.FrontPanelRuntime");
				element.AttributePropertyValues[key2] = keyValuePair.Value;
				item.AttributePropertyValues.Remove(keyValuePair.Key);
			}
		}
	}

	public void OnImportsSatisfied()
	{
		_factory = Host.GetExportedValue<XamlElementFactory>();
	}
}
