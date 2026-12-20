using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Resources;

namespace NationalInstruments.Core;

public static class ReflectionHelpers
{
	private static Assembly[] _baseAssemblies = new Assembly[2]
	{
		typeof(object).Assembly,
		typeof(Canvas).Assembly
	};

	private static List<Assembly> _xapAssemblies = null;

	private static IEnumerable<Assembly> _availableAssemblies = null;

	private static Memo<Type, IEnumerable<PropertyInfo>> _propertiesPerTypeMemo = new FuncMemo<Type, IEnumerable<PropertyInfo>>((Type t) => t.GetProperties());

	private static Memo<PropertyInfo, TypeConverterAttribute> _propertyTypeConverterAttributes = new FuncMemo<PropertyInfo, TypeConverterAttribute>((PropertyInfo pi) => pi.GetCustomAttributes(typeof(TypeConverterAttribute), inherit: true).FirstOrDefault() as TypeConverterAttribute);

	private static Memo<Type, object[]> _typeAttributes = new FuncMemo<Type, object[]>((Type t) => t.GetCustomAttributes(inherit: true));

	private static Memo<Type, IEnumerable<FieldInfo>> _staticDependencyPropertyFieldsPerTypeMemo = new FuncMemo<Type, IEnumerable<FieldInfo>>((Type type) => from field in type.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy)
		where (object)field.FieldType == typeof(DependencyProperty)
		select field);

	private static Collection<XmlnsDefinition> _xmlnsDefinitions = null;

	private static Collection<XmlnsPrefixAttribute> _xmlnsPrefixes = null;

	private static Memo<Type, string> _typeXmlnsMemo = new FuncMemo<Type, string>(LookupXmlnsFromType);

	public static IEnumerable<Assembly> AvailableAssemblies
	{
		get
		{
			return _availableAssemblies ?? XAPAssemblies().Concat(_baseAssemblies);
		}
		set
		{
			_availableAssemblies = value.Concat(XAPAssemblies()).Concat(Enumerable.Repeat(typeof(int).Assembly, 1)).Distinct();
			if (AvailableAssembliesChanged != null)
			{
				AvailableAssembliesChanged(null, new EventArgs());
			}
		}
	}

	public static event EventHandler AvailableAssembliesChanged;

	public static void CacheXAPAssemblies()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_xapAssemblies != null)
		{
			return;
		}
		_xapAssemblies = new List<Assembly>();
		foreach (AssemblyPart item in (PresentationFrameworkCollection<AssemblyPart>)(object)Deployment.Current.Parts)
		{
			StreamResourceInfo resourceStream = Application.GetResourceStream(new Uri(item.Source, UriKind.Relative)).Result;
			_xapAssemblies.Add(new AssemblyPart().Load(resourceStream.Stream));
		}
		// OpenSilver/WASM port: Deployment.Current.Parts is empty on WASM; fall back to AppDomain assemblies
		if (_xapAssemblies.Count == 0 || OperatingSystem.IsBrowser())
		{
			foreach (Assembly asm in AppDomain.CurrentDomain.GetAssemblies())
			{
				if (!_xapAssemblies.Contains(asm))
				{
					_xapAssemblies.Add(asm);
				}
			}
		}
	}

	internal static List<Assembly> XAPAssemblies()
	{
		if (_xapAssemblies == null)
		{
			CacheXAPAssemblies();
		}
		return _xapAssemblies;
	}

	public static void InvokeAvailableAssembliesChanged(EventArgs e)
	{
		AvailableAssembliesChanged?.Invoke(null, e);
	}

	public static IEnumerable<PropertyInfo> GetPropertiesForType(Type t)
	{
		return _propertiesPerTypeMemo[t];
	}

	public static PropertyInfo GetPropertyForType(Type t, string propertyName)
	{
		return _propertiesPerTypeMemo[t].FirstOrDefault((PropertyInfo pi) => pi.Name == propertyName);
	}

	public static TypeConverterAttribute GetTypeConverterAttributeForProperty(PropertyInfo propertyInfo)
	{
		return _propertyTypeConverterAttributes[propertyInfo];
	}

	public static TAttribute[] GetAttributesForType<TAttribute>(Type owningType)
	{
		return _typeAttributes[owningType].OfType<TAttribute>().ToArray();
	}

	public static TypeConverterAttribute GetTypeConverterAttributeForType(Type type)
	{
		return GetAttributesForType<TypeConverterAttribute>(type).FirstOrDefault();
	}

	public static IEnumerable<FieldInfo> StaticDependencyPropertyFields(Type t)
	{
		return _staticDependencyPropertyFieldsPerTypeMemo[t];
	}

	public static IEnumerable<XmlnsDefinition> GetDefinitionFromXmlns(string xmlns)
	{
		if (_xmlnsDefinitions == null)
		{
			LoadXmlnsMappings();
		}
		return _xmlnsDefinitions.Where((XmlnsDefinition xmlnsDefinition) => xmlnsDefinition.XmlNamespace == xmlns);
	}

	public static string GetXmlnsFromType(Type type)
	{
		return _typeXmlnsMemo[type];
	}

	private static string LookupXmlnsFromType(Type type)
	{
		// OpenSilver/WASM port: OpenSilver assembly replaces System.Windows/PresentationFramework
		if ((object)type.Assembly == typeof(Canvas).Assembly)
		{
			return "http://schemas.microsoft.com/winfx/2006/xaml/presentation";
		}
		switch (type.Assembly.FullName)
		{
		case "PresentationFramework, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35":
		case "PresentationCore, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35":
		case "PresentationFramework, Version=3.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35":
		case "PresentationCore, Version=3.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35":
		case "System.Windows, Version=2.0.5.0, Culture=neutral, PublicKeyToken=7cec85d7bea7798e":
		case "System.Windows, Version=5.0.5.0, Culture=neutral, PublicKeyToken=7cec85d7bea7798e":
			return "http://schemas.microsoft.com/winfx/2006/xaml/presentation";
		default:
			return string.Format(CultureInfo.InvariantCulture, "clr-namespace:{0};assembly={1}", new object[2]
			{
				type.Namespace,
				type.Assembly.FullName.Split(new char[1] { ',' })[0]
			});
		}
	}

	public static string GetPrefixForXmlns(string xmlns)
	{
		if (_xmlnsPrefixes == null)
		{
			LoadXmlnsMappings();
		}
		XmlnsPrefixAttribute val = _xmlnsPrefixes.FirstOrDefault((XmlnsPrefixAttribute prefixAttribute) => prefixAttribute.XmlNamespace == xmlns);
		if (val == null)
		{
			return null;
		}
		return val.Prefix;
	}

	private static void LoadXmlnsMappings()
	{
		_xmlnsDefinitions = new Collection<XmlnsDefinition>();
		_xmlnsPrefixes = new Collection<XmlnsPrefixAttribute>();
		foreach (Assembly availableAssembly in AvailableAssemblies)
		{
			LoadXmlnsMappingsForAssembly(availableAssembly, _xmlnsDefinitions, _xmlnsPrefixes);
		}
	}

	private static void LoadXmlnsMappingsForAssembly(Assembly assembly, Collection<XmlnsDefinition> xmlnsDefinitions, Collection<XmlnsPrefixAttribute> xmlnsPrefixes)
	{
		try
		{
			object[] customAttributes = assembly.GetCustomAttributes(typeof(XmlnsDefinitionAttribute), inherit: false);
			foreach (XmlnsDefinitionAttribute item in customAttributes.OfType<XmlnsDefinitionAttribute>())
			{
				xmlnsDefinitions.Add(new XmlnsDefinition(item.XmlNamespace, item.ClrNamespace, assembly));
			}
			object[] customAttributes2 = assembly.GetCustomAttributes(typeof(XmlnsPrefixAttribute), inherit: false);
			xmlnsPrefixes.AddRange(customAttributes2.OfType<XmlnsPrefixAttribute>());
		}
		catch
		{
		}
	}
}
