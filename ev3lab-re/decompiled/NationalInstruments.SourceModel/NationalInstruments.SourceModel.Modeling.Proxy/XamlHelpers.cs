using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows;
using NationalInstruments.Composition;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

public static class XamlHelpers
{
	private static Regex _assemblyRegex = new Regex("(clr-namespace:([^;]+);)(assembly=(.+))");

	private static Memo<KeyValuePair<string, string>, Type> _resolveTypeMemo = new FuncMemo<KeyValuePair<string, string>, Type>((KeyValuePair<string, string> kvp) => ResolveType(kvp));

	// OpenSilver/WASM port: safely handle ReflectionTypeLoadException when scanning AppDomain assemblies
	private static Memo<Assembly, Type[]> _typesPerAssemblyMemo = new FuncMemo<Assembly, Type[]>((Assembly assembly) => SafeGetTypes(assembly));

	private static Type[] SafeGetTypes(Assembly assembly)
	{
		try
		{
			return assembly.GetTypes();
		}
		catch (ReflectionTypeLoadException ex)
		{
			return ex.Types.Where((Type t) => (object)t != null).ToArray();
		}
		catch
		{
			return Type.EmptyTypes;
		}
	}

	private static Dictionary<Type, IEnumerable<PropertyEntry>> _clrPropertyEntriesPerType = new Dictionary<Type, IEnumerable<PropertyEntry>>();

	private static Dictionary<Type, Memo<PropertyIdentifier, Type>> _propertyTypeMemos = new Dictionary<Type, Memo<PropertyIdentifier, Type>>();

	public static Type ResolveType(string name, string ns)
	{
		return _resolveTypeMemo[new KeyValuePair<string, string>(name, ns)];
	}

	private static Type ResolveType(KeyValuePair<string, string> xamlName)
	{
		IEnumerable<KeyValuePair<string, Assembly>> source = MatchXmlNamespace(xamlName.Value);
		return source.Select((KeyValuePair<string, Assembly> thing) => FindFullNamedTypeInAssembly(thing.Value, thing.Key + "." + xamlName.Key)).FirstOrDefault((Type type) => (object)type != null);
	}

	internal static Type ResolveNamespaceQualifiedType(string typeName)
	{
		IEnumerable<Assembly> availableAssemblies = ReflectionHelpers.AvailableAssemblies;
		return availableAssemblies.Select((Assembly a) => FindFullNamedTypeInAssembly(a, typeName)).FirstOrDefault((Type type) => (object)type != null);
	}

	private static IEnumerable<KeyValuePair<string, Assembly>> MatchXmlNamespace(string ns)
	{
		List<KeyValuePair<string, Assembly>> list = new List<KeyValuePair<string, Assembly>>();
		Match match = _assemblyRegex.Match(ns);
		if (match.Success)
		{
			string clrNamespace = match.Groups[2].Value;
			string assemblyName = match.Groups[4].Value;
			IEnumerable<KeyValuePair<string, Assembly>> collection = from assembly in ReflectionHelpers.AvailableAssemblies
				where assembly.FullName.StartsWith(assemblyName, StringComparison.Ordinal)
				select new KeyValuePair<string, Assembly>(clrNamespace, assembly);
			list.AddRange(collection);
		}
		else
		{
			IEnumerable<XmlnsDefinition> definitionFromXmlns = ReflectionHelpers.GetDefinitionFromXmlns(ns);
			if (definitionFromXmlns != null)
			{
				list.AddRange(definitionFromXmlns.Select((XmlnsDefinition definition) => new KeyValuePair<string, Assembly>(definition.ClrNamespace, definition.Assembly)));
			}
		}
		return list;
	}

	private static Type[] GetTypesForAssembly(Assembly assembly)
	{
		return _typesPerAssemblyMemo[assembly];
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private static Type FindTypeInAssembly(Assembly assembly, string typeName)
	{
		return GetTypesForAssembly(assembly).FirstOrDefault((Type t) => t.Name == typeName);
	}

	private static Type FindFullNamedTypeInAssembly(Assembly assembly, string fullName)
	{
		return GetTypesForAssembly(assembly).FirstOrDefault((Type t) => t.FullName == fullName);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Qualifed", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Onwer", Justification = "TODO")]
	public static DependencyProperty ResolveDependencyProperty(string fullQualifedPropertyName, Type knownOnwerType, string defaultNamespace)
	{
		string[] array = fullQualifedPropertyName.Split(new char[2] { '.', ':' });
		return XamlElement.GetAttachedPropertyObject(array.Length switch
		{
			1 => knownOnwerType, 
			2 => ResolveType(array[0], defaultNamespace), 
			3 => ResolveType(array[1], defaultNamespace), 
			_ => throw new ArgumentException("Qualified property name should not have more than three parts."), 
		}, array.Last());
	}

	[SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "1#", Justification = "wedon'tneedtheuriversion")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "expectedOwnerType", Justification = "TODO")]
	public static PropertyIdentifier MakePropertyIdentifier(string propertyName, string namespaceUri, Type expectedOwnerType)
	{
		if (Enumerable.Contains(propertyName, '.'))
		{
			string[] array = propertyName.Split(new char[1] { '.' });
			if (array.Length > 2)
			{
				throw new ArgumentException("Property name has too many parts.", "propertyName");
			}
			string name = array[0];
			string name2 = array[1];
			Type type = ResolveType(name, namespaceUri);
			if ((object)type != null)
			{
				PropertyInfo property = type.GetProperty(name2, BindingFlags.Instance | BindingFlags.Public);
				if ((object)property != null)
				{
					type = null;
				}
			}
			return new PropertyIdentifier(name2, type);
		}
		return new PropertyIdentifier(propertyName);
	}

	public static object MatchPublicStaticProperty(Type owningType, string fieldName)
	{
		return owningType.GetProperty(fieldName, BindingFlags.Static | BindingFlags.Public)?.GetValue(null, null);
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "CLR", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "t", Justification = "TODO")]
	public static IEnumerable<PropertyEntry> GetCLRPropertyEntriesForType(Type t, ICompositionHost host)
	{
		if (!_clrPropertyEntriesPerType.ContainsKey(t))
		{
			IEnumerable<PropertyInfo> propertiesForType = ReflectionHelpers.GetPropertiesForType(t);
			IEnumerable<PropertyEntry> value;
			if (propertiesForType != null)
			{
				IPropertyMetadataProvider propertyMetadata = host.CompositionContainer.GetExportedValueOrDefault<IPropertyMetadataProvider>();
				value = propertiesForType.Select((Func<PropertyInfo, PropertyEntry>)((PropertyInfo info) => new CLRPropertyEntry(info, propertyMetadata))).ToArray();
			}
			else
			{
				value = Enumerable.Empty<PropertyEntry>();
			}
			_clrPropertyEntriesPerType[t] = value;
		}
		return _clrPropertyEntriesPerType[t];
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Ident", Justification = "TODO")]
	public static Type GetPropertyType(Type ownerType, PropertyIdentifier propIdent)
	{
		if (!_propertyTypeMemos.ContainsKey(ownerType))
		{
			_propertyTypeMemos[ownerType] = new FuncMemo<PropertyIdentifier, Type>((PropertyIdentifier identifier) => FindPropertyType(ownerType, identifier));
		}
		return _propertyTypeMemos[ownerType][propIdent];
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private static Type FindPropertyType(Type reflectedType, PropertyIdentifier propIdent)
	{
		object propertyObject = propIdent.GetPropertyObject(reflectedType, favorDependencyProperty: false);
		if (propertyObject != null)
		{
			if (propertyObject is PropertyInfo)
			{
				return (propertyObject as PropertyInfo).PropertyType;
			}
			if (propertyObject is DependencyProperty)
			{
				Type type = propIdent.AttachedType ?? reflectedType;
				BindingFlags bindingAttr = (((object)propIdent.AttachedType != null) ? (BindingFlags.Static | BindingFlags.Public) : (BindingFlags.Instance | BindingFlags.Public));
				return type.GetMethod("Get" + propIdent.Name, bindingAttr)?.ReturnType;
			}
			return null;
		}
		return null;
	}
}
