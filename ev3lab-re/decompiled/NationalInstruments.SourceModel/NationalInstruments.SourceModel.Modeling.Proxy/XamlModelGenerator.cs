using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Xml;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.Modeling.Proxy.TypeConverters;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

[Export(typeof(XamlModelGenerator))]
[PartCreationPolicy(CreationPolicy.Shared)]
public class XamlModelGenerator
{
	private static string _xamlNamespace;

	private Dictionary<string, string> _usedPrefixes = new Dictionary<string, string>();

	private XamlGeneratorOption _options;

	private static XamlPlatformOption _platform;

	public XmlWriter XmlWriter { get; set; }

	public static XamlPlatformOption Platform
	{
		get
		{
			return _platform;
		}
		set
		{
			if (value == XamlPlatformOption.Current)
			{
				_platform = XamlPlatformOption.Silverlight;
			}
			else
			{
				_platform = value;
			}
		}
	}

	public PropertyContext PropertyContext { get; set; }

	[ImportMany]
	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public IEnumerable<Lazy<IXamlElementGenerator, IXamlElementGeneratorMetadata>> Generators { get; set; }

	[ImportMany]
	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public IEnumerable<Lazy<TypeConverter, ITypeConverterMetadata>> TypeConverters { get; set; }

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static XamlModelGenerator()
	{
		_xamlNamespace = "http://schemas.microsoft.com/winfx/2006/xaml";
		Platform = XamlPlatformOption.Current;
	}

	public void Initialize(XmlWriter writer, XamlGeneratorOption options, PropertyContext propertyContext)
	{
		XmlWriter = writer;
		_options = options;
		_usedPrefixes["NationalInstruments.Designer"] = "nidesigner";
		PropertyContext = propertyContext;
	}

	internal static bool FilterProperty(Type proxyType, PropertyIdentifier property, XamlGeneratorOption option)
	{
		if (property.Name == "Name" && typeof(FrameworkElement).IsAssignableFrom(proxyType) && property.GetPropertyObject(proxyType, favorDependencyProperty: false) is PropertyInfo propertyInfo && (object)propertyInfo.DeclaringType == typeof(FrameworkElement))
		{
			return true;
		}
		if (property.Name == "DataContext")
		{
			return true;
		}
		if ((object)proxyType == typeof(TextBlock) && property.Name == "Content")
		{
			return true;
		}
		if ((object)proxyType == typeof(ListBox) && property.Name == "SelectedItem")
		{
			return true;
		}
		if ((object)property.AttachedType == typeof(DataTemplateProxy) && property.Name == "ContextID")
		{
			return option == XamlGeneratorOption.CompileTime;
		}
		if (proxyType.Name == "Cursor" && property.Name == "TargetTemplate")
		{
			return true;
		}
		if (property.Name == "ShapeType")
		{
			return true;
		}
		if (proxyType.IsSubclassOf(typeof(GeneralTransform)) && property.Name == "Inverse")
		{
			return true;
		}
		if (proxyType.Name == "GenericAnimation" && property.Name == "Storyboard")
		{
			return true;
		}
		return false;
	}

	public void GenerateXamlElement(XamlElement xamlElement, XamlGeneratingHints hints)
	{
		if (xamlElement != null)
		{
			Lazy<IXamlElementGenerator, IXamlElementGeneratorMetadata> lazy = Generators.FirstOrDefault((Lazy<IXamlElementGenerator, IXamlElementGeneratorMetadata> lazy2) => (object)lazy2.Metadata.GeneratedType == xamlElement.GetType());
			IXamlElementGenerator xamlElementGenerator = ((lazy != null) ? lazy.Value : Generators.First((Lazy<IXamlElementGenerator, IXamlElementGeneratorMetadata> lazy2) => (object)lazy2.Metadata.GeneratedType == typeof(XamlElement)).Value);
			xamlElementGenerator.GenerateXamlElement(this, xamlElement, hints);
		}
	}

	public void WriteObject(object value)
	{
		WriteObject(value, string.Empty);
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	public void WriteObject(object value, string key)
	{
		Type type = value.GetType();
		if (value is IList)
		{
			WriteList(value as IList);
		}
		else if (value is IDictionary)
		{
			WriteDictionary(value as IDictionary);
		}
		else
		{
			if (type.IsGenericType)
			{
				return;
			}
			string xmlnsFromType = ReflectionHelpers.GetXmlnsFromType(type);
			string text = XmlWriter.LookupPrefix(xmlnsFromType);
			XmlWriter.WriteStartElement(text ?? "local", type.Name, xmlnsFromType);
			if (!string.IsNullOrEmpty(key))
			{
				XmlWriter.WriteAttributeString("Key", _xamlNamespace, key);
			}
			string text2 = null;
			object[] customAttributes = type.GetCustomAttributes(typeof(ContentPropertyAttribute), inherit: true);
			if (customAttributes.Any())
			{
				object obj = customAttributes[0];
				text2 = ((ContentPropertyAttribute)((obj is ContentPropertyAttribute) ? obj : null)).Name;
			}
			object obj2;
			try
			{
				obj2 = Activator.CreateInstance(type);
			}
			catch (MissingMethodException)
			{
				obj2 = null;
			}
			List<XamlElementPropertyInfo> list = new List<XamlElementPropertyInfo>();
			List<XamlElementPropertyInfo> list2 = new List<XamlElementPropertyInfo>();
			PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.FlattenHierarchy);
			PropertyInfo[] array = properties;
			foreach (PropertyInfo propertyInfo in array)
			{
				PropertyIdentifier propertyIdentifier = new PropertyIdentifier(propertyInfo.Name);
				if (propertyInfo.Name == "DataContext" || (object)propertyInfo.PropertyType == typeof(ControlTemplate))
				{
					continue;
				}
				try
				{
					if (FilterProperty(type, propertyIdentifier, _options))
					{
						continue;
					}
					object value2 = propertyInfo.GetValue(value, null);
					if (value2 != null && (obj2 == null || !value2.Equals(propertyInfo.GetValue(obj2, null))) && propertyInfo.CanWrite && (object)propertyInfo.GetSetMethod() != null)
					{
						XamlElementPropertyInfo xamlElementPropertyInfo = new XamlElementPropertyInfo();
						xamlElementPropertyInfo.PropertyIdentifier = propertyIdentifier;
						if (CanSerialize(value2))
						{
							xamlElementPropertyInfo.Value = Serialize(value2);
							list.Add(xamlElementPropertyInfo);
						}
						else
						{
							xamlElementPropertyInfo.Value = value2;
							list2.Add(xamlElementPropertyInfo);
						}
					}
				}
				catch (TargetInvocationException)
				{
				}
			}
			foreach (XamlElementPropertyInfo item in list)
			{
				XmlWriter.WriteAttributeString(item.PropertyIdentifier.FullName, ReflectionHelpers.GetXmlnsFromType(item.PropertyIdentifier.AttachedType ?? type), item.Value as string);
			}
			foreach (XamlElementPropertyInfo item2 in list2)
			{
				object value3 = item2.Value;
				string localName = (item2.PropertyIdentifier.AttachedType ?? type).Name + "." + item2.PropertyIdentifier.Name;
				bool flag = (!(value3 is IList) && !(value3 is IDictionary)) || item2.PropertyIdentifier.Name != text2;
				if (flag)
				{
					XmlWriter.WriteStartElement(text ?? "local", localName, xmlnsFromType);
				}
				WriteObject(value3);
				if (flag)
				{
					XmlWriter.WriteEndElement();
				}
			}
			XmlWriter.WriteEndElement();
		}
	}

	private void WriteList(IList list)
	{
		foreach (object item in list)
		{
			WriteObject(item);
		}
	}

	private void WriteDictionary(IDictionary dictionary)
	{
		foreach (object key in dictionary.Keys)
		{
			WriteObject(dictionary[key], key.ToString());
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public string Serialize(object value)
	{
		if (value == null)
		{
			string text = XmlWriter.LookupPrefix(_xamlNamespace);
			if (!string.IsNullOrEmpty(text))
			{
				text += ":";
			}
			return string.Format(CultureInfo.InvariantCulture, "{{{0}Null}}", new object[1] { text });
		}
		Type type = value.GetType();
		Lazy<TypeConverter, ITypeConverterMetadata> lazy = TypeConverters.FirstOrDefault((Lazy<TypeConverter, ITypeConverterMetadata> i) => (object)i.Metadata.ConvertedType == type);
		TypeConverterAttribute typeConverterAttributeForType = ReflectionHelpers.GetTypeConverterAttributeForType(type);
		if (typeConverterAttributeForType != null)
		{
			TypeConverter typeConverter = Activator.CreateInstance(Type.GetType(typeConverterAttributeForType.ConverterTypeName)) as TypeConverter;
			return typeConverter.ConvertToString(value);
		}
		if (lazy != null && lazy.Value.CanConvertTo(null, typeof(string)))
		{
			return lazy.Value.ConvertTo(null, CultureInfo.InvariantCulture, value, typeof(string)) as string;
		}
		if (value is Type)
		{
			if (XTypeMarkupSupported(Platform, _options))
			{
				string value2 = XmlWriter.LookupPrefix(_xamlNamespace);
				Type type2 = (Type)value;
				StringBuilder stringBuilder = new StringBuilder("{");
				stringBuilder.Append(value2);
				stringBuilder.Append(":Type ");
				string xmlnsFromType = ReflectionHelpers.GetXmlnsFromType(type2);
				string value3 = XmlWriter.LookupPrefix(xmlnsFromType);
				if (!string.IsNullOrEmpty(value3))
				{
					stringBuilder.Append(value3);
					stringBuilder.Append(":");
				}
				stringBuilder.Append(type2.Name);
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}
			return (value as Type).AssemblyQualifiedName;
		}
		if (type.Name.StartsWith("Nullable", StringComparison.Ordinal))
		{
			if (value != null)
			{
				return value.ToString();
			}
		}
		else if ((object)type == typeof(string) || type.IsEnum)
		{
			return value.ToString();
		}
		return null;
	}

	public bool CanSerialize(object value)
	{
		if (value == null)
		{
			return true;
		}
		Type type = value.GetType();
		TypeConverterAttribute typeConverterAttributeForType = ReflectionHelpers.GetTypeConverterAttributeForType(type);
		Lazy<TypeConverter, ITypeConverterMetadata> lazy = TypeConverters.FirstOrDefault((Lazy<TypeConverter, ITypeConverterMetadata> i) => (object)i.Metadata.ConvertedType == type);
		if (typeConverterAttributeForType == null && (lazy == null || !lazy.Value.CanConvertTo(null, typeof(string))))
		{
			if ((object)type != typeof(string) && !type.IsEnum && (!type.Name.StartsWith("Nullable", StringComparison.Ordinal) || type.GetGenericArguments().Length != 1 || !CanSerialize(type.GetGenericArguments()[0])))
			{
				return value is Type;
			}
			return true;
		}
		return true;
	}

	internal static bool XTypeMarkupSupported(XamlPlatformOption platform, XamlGeneratorOption option)
	{
		if (platform != XamlPlatformOption.WPF)
		{
			return option == XamlGeneratorOption.DesignTime;
		}
		return true;
	}

	public string MakePrefix(string ns)
	{
		if (Enumerable.Contains(_usedPrefixes.Keys, ns))
		{
			return _usedPrefixes[ns];
		}
		string text = ReflectionHelpers.GetPrefixForXmlns(ns) ?? BuildPrefixFromNamespace(ns);
		if (_usedPrefixes.ContainsValue(text))
		{
			int i;
			for (i = 0; _usedPrefixes.ContainsValue(text + i); i++)
			{
			}
			_usedPrefixes.Add(ns, text + i);
		}
		else
		{
			_usedPrefixes.Add(ns, text);
		}
		return _usedPrefixes[ns];
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private string BuildPrefixFromNamespace(string ns)
	{
		string text = new string(ns.Where((char c) => char.IsLetter(c)).ToArray());
		return text.Substring(text.Length - 5);
	}
}
