using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace NationalInstruments.SourceModel.DataTypes;

public static class IDataTypeExtensions
{
	public static IConstructorInfo GetConstructor(this IDataType thisDataType, IDataType[] types)
	{
		return thisDataType.GetConstructor(BindingFlags.Instance | BindingFlags.Public, null, CallingConventions.Any, types, null);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Attr", Justification = "TODO")]
	public static IConstructorInfo GetConstructor(this IDataType thisDataType, BindingFlags bindingAttr, Binder binder, IDataType[] types, ParameterModifier[] modifiers)
	{
		return thisDataType.GetConstructor(bindingAttr, binder, CallingConventions.Any, types, modifiers);
	}

	public static IConstructorInfo[] GetConstructors(this IDataType thisDataType)
	{
		return thisDataType.GetConstructors(BindingFlags.Instance | BindingFlags.Public);
	}

	public static IEventInfo GetEvent(this IDataType thisDataType, string name)
	{
		return thisDataType.GetEvent(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
	}

	public static IEventInfo[] GetEvents(this IDataType thisDataType)
	{
		return thisDataType.GetEvents(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
	}

	public static IFieldInfo GetField(this IDataType thisDataType, string name)
	{
		return thisDataType.GetField(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
	}

	public static IFieldInfo[] GetFields(this IDataType thisDataType)
	{
		return thisDataType.GetFields(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
	}

	public static IDataType GetInterface(this IDataType thisDataType, string name)
	{
		return thisDataType.GetInterface(name, ignoreCase: false);
	}

	public static IMemberInfo[] GetMember(this IDataType thisDataType, string name)
	{
		return thisDataType.GetMember(name, MemberTypes.All, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Attr", Justification = "TODO")]
	public static IMemberInfo[] GetMember(this IDataType thisDataType, string name, BindingFlags bindingAttr)
	{
		return thisDataType.GetMember(name, MemberTypes.All, bindingAttr);
	}

	public static IMemberInfo[] GetMembers(this IDataType thisDataType)
	{
		return thisDataType.GetMembers(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
	}

	public static IMethodInfo GetMethod(this IDataType thisDataType, string name)
	{
		return thisDataType.GetMethod(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public, null, CallingConventions.Any, new IDataType[0], null);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Attr", Justification = "TODO")]
	public static IMethodInfo GetMethod(this IDataType thisDataType, string name, BindingFlags bindingAttr)
	{
		return thisDataType.GetMethod(name, bindingAttr, null, CallingConventions.Any, new IDataType[0], null);
	}

	public static IMethodInfo GetMethod(this IDataType thisDataType, string name, IDataType[] types)
	{
		return thisDataType.GetMethod(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public, null, CallingConventions.Any, types, null);
	}

	public static IMethodInfo GetMethod(this IDataType thisDataType, string name, IDataType[] types, ParameterModifier[] modifiers)
	{
		return thisDataType.GetMethod(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public, null, CallingConventions.Any, types, modifiers);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Attr", Justification = "TODO")]
	public static IMethodInfo GetMethod(this IDataType thisDataType, string name, BindingFlags bindingAttr, Binder binder, IDataType[] types, ParameterModifier[] modifiers)
	{
		return thisDataType.GetMethod(name, bindingAttr, binder, CallingConventions.Any, types, modifiers);
	}

	public static IMethodInfo[] GetMethods(this IDataType thisDataType)
	{
		return thisDataType.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
	}

	public static IDataType GetNestedType(this IDataType thisDataType, string name)
	{
		return thisDataType.GetNestedType(name, BindingFlags.Public);
	}

	public static IDataType[] GetNestedTypes(this IDataType thisDataType)
	{
		return thisDataType.GetNestedTypes(BindingFlags.Public);
	}

	public static IPropertyInfo[] GetProperties(this IDataType thisDataType)
	{
		return thisDataType.GetProperties(BindingFlags.Public);
	}

	public static IPropertyInfo GetProperty(this IDataType thisDataType, string name)
	{
		return thisDataType.GetProperty(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public, null, null, new IDataType[0], null);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Attr", Justification = "TODO")]
	public static IPropertyInfo GetProperty(this IDataType thisDataType, string name, BindingFlags bindingAttr)
	{
		return thisDataType.GetProperty(name, bindingAttr, null, null, new IDataType[0], null);
	}

	public static IPropertyInfo GetProperty(this IDataType thisDataType, string name, IDataType returnType)
	{
		return thisDataType.GetProperty(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public, null, returnType, new IDataType[0], null);
	}

	public static IPropertyInfo GetProperty(this IDataType thisDataType, string name, IDataType[] types)
	{
		return thisDataType.GetProperty(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public, null, null, types, null);
	}

	public static IPropertyInfo GetProperty(this IDataType thisDataType, string name, IDataType returnType, IDataType[] types)
	{
		return thisDataType.GetProperty(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public, null, returnType, types, null);
	}

	public static IPropertyInfo GetProperty(this IDataType thisDataType, string name, IDataType returnType, IDataType[] types, ParameterModifier[] modifiers)
	{
		return thisDataType.GetProperty(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public, null, returnType, types, modifiers);
	}
}
