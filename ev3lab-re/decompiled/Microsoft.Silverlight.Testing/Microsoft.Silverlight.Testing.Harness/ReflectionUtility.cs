using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.Silverlight.Testing.UnitTesting.Metadata;

namespace Microsoft.Silverlight.Testing.Harness;

public static class ReflectionUtility
{
	public static ICollection<Type> GetTypesWithAttribute(Assembly assembly, Type decoratingAttribute)
	{
		if ((object)assembly == null)
		{
			throw new ArgumentNullException("assembly");
		}
		ICollection<Type> collection = new List<Type>();
		Type[] exportedTypes = assembly.GetExportedTypes();
		foreach (Type type in exportedTypes)
		{
			if (type.IsClass && type.IsDefined(decoratingAttribute, inherit: false))
			{
				collection.Add(type);
			}
		}
		return collection;
	}

	public static ICollection<Attribute> GetAttributes(MemberInfo member, Type decoratingAttribute)
	{
		return GetAttributes(member, decoratingAttribute, inherit: false);
	}

	public static ICollection<Attribute> GetAttributes(MemberInfo member, Type decoratingAttribute, bool inherit)
	{
		if ((object)member == null)
		{
			throw new ArgumentNullException("member");
		}
		return new List<Attribute>(member.GetCustomAttributes(decoratingAttribute, inherit).OfType<Attribute>());
	}

	public static ICollection<Attribute> GetAttributes(ITestMethod method, Type decoratingAttribute, bool inherit)
	{
		if (method == null)
		{
			throw new ArgumentNullException("method");
		}
		if ((object)decoratingAttribute == null)
		{
			throw new ArgumentNullException("decoratingAttribute");
		}
		ICollection<Attribute> attributes = GetAttributes(method.Method, decoratingAttribute, inherit);
		IEnumerable<Attribute> dynamicAttributes = method.GetDynamicAttributes();
		if (dynamicAttributes != null)
		{
			foreach (Attribute item in dynamicAttributes)
			{
				if (decoratingAttribute.IsAssignableFrom(item.GetType()))
				{
					attributes.Add(item);
				}
			}
		}
		return attributes;
	}

	public static IList<Assembly> GetAssembliesFromInstances(IEnumerable<object> objects)
	{
		List<Assembly> list = new List<Assembly>();
		foreach (object item in objects ?? ((IEnumerable<object>)new object[0]))
		{
			if (item != null)
			{
				Type type = item.GetType();
				if (!list.Contains(type.Assembly))
				{
					list.Add(type.Assembly);
				}
			}
		}
		return list;
	}

	public static IList<Assembly> GetAssemblies(params Type[] types)
	{
		List<Assembly> list = new List<Assembly>();
		Type[] array = types ?? new Type[0];
		foreach (Type type in array)
		{
			if ((object)type != null && !list.Contains(type.Assembly))
			{
				list.Add(type.Assembly);
			}
		}
		return list;
	}

	private static Attribute GetAttribute(ICollection<Attribute> attributes)
	{
		if (attributes.Count > 1)
		{
			throw new InvalidOperationException();
		}
		return attributes.FirstOrDefault();
	}

	public static Attribute GetAttribute(MemberInfo member, Type decoratingAttribute)
	{
		return GetAttribute(GetAttributes(member, decoratingAttribute));
	}

	public static Attribute GetAttribute(ITestMethod method, Type decoratingAttribute)
	{
		return GetAttribute(method, decoratingAttribute, inherit: false);
	}

	public static Attribute GetAttribute(ITestMethod method, Type decoratingAttribute, bool inherit)
	{
		return GetAttribute(GetAttributes(method, decoratingAttribute, inherit));
	}

	public static bool HasAttribute(MemberInfo member, Type decoratingAttribute)
	{
		return GetAttributes(member, decoratingAttribute).Count > 0;
	}

	public static bool HasAttribute(ITestMethod method, Type decoratingAttribute)
	{
		return GetAttributes(method, decoratingAttribute, inherit: false).Count > 0;
	}

	public static ICollection<MethodInfo> GetMethodsWithAttribute(Type type, Type decoratingAttribute)
	{
		if ((object)type == null)
		{
			throw new ArgumentNullException("type");
		}
		ICollection<MethodInfo> collection = new List<MethodInfo>(2);
		MethodInfo[] methods = type.GetMethods();
		foreach (MethodInfo methodInfo in methods)
		{
			if ((object)methodInfo != null && methodInfo.IsDefined(decoratingAttribute, inherit: true))
			{
				collection.Add(methodInfo);
			}
		}
		return collection;
	}

	public static MethodInfo GetOneMethodWithAttribute(Type type, Type decoratingAttribute)
	{
		ICollection<MethodInfo> methodsWithAttribute = GetMethodsWithAttribute(type, decoratingAttribute);
		if (methodsWithAttribute.Count > 1)
		{
			throw new InvalidOperationException();
		}
		return methodsWithAttribute.FirstOrDefault();
	}
}
