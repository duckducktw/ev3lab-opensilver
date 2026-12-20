using System;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.Serialization;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization;

internal static class JsonTypeReflector
{
	public const string IdPropertyName = "$id";

	public const string RefPropertyName = "$ref";

	public const string TypePropertyName = "$type";

	public const string ValuePropertyName = "$value";

	public const string ArrayValuesPropertyName = "$values";

	public const string ShouldSerializePrefix = "ShouldSerialize";

	public const string SpecifiedPostfix = "Specified";

	private static readonly ThreadSafeStore<ICustomAttributeProvider, Type> JsonConverterTypeCache = new ThreadSafeStore<ICustomAttributeProvider, Type>(GetJsonConverterTypeFromAttribute);

	private static readonly ThreadSafeStore<ICustomAttributeProvider, Type> TypeConverterTypeCache = new ThreadSafeStore<ICustomAttributeProvider, Type>(GetTypeConverterTypeFromAttribute);

	private static bool? _dynamicCodeGeneration;

	private static bool? _fullyTrusted;

	public static bool DynamicCodeGeneration
	{
		get
		{
			if (!_dynamicCodeGeneration.HasValue)
			{
				_dynamicCodeGeneration = false;
			}
			return _dynamicCodeGeneration.Value;
		}
	}

	public static bool FullyTrusted
	{
		get
		{
			if (!_fullyTrusted.HasValue)
			{
				_fullyTrusted = false;
			}
			return _fullyTrusted.Value;
		}
	}

	public static ReflectionDelegateFactory ReflectionDelegateFactory => LateBoundReflectionDelegateFactory.Instance;

	private static Type GetTypeConverterTypeFromAttribute(ICustomAttributeProvider attributeProvider)
	{
		TypeConverterAttribute attribute = GetAttribute<TypeConverterAttribute>(attributeProvider);
		if (attribute == null)
		{
			return null;
		}
		return Type.GetType(attribute.ConverterTypeName);
	}

	private static Type GetTypeConverterType(ICustomAttributeProvider attributeProvider)
	{
		return TypeConverterTypeCache.Get(attributeProvider);
	}

	public static JsonContainerAttribute GetJsonContainerAttribute(Type type)
	{
		return CachedAttributeGetter<JsonContainerAttribute>.GetAttribute(type.GetCustomAttributeProvider());
	}

	public static JsonObjectAttribute GetJsonObjectAttribute(Type type)
	{
		return GetJsonContainerAttribute(type) as JsonObjectAttribute;
	}

	public static JsonArrayAttribute GetJsonArrayAttribute(Type type)
	{
		return GetJsonContainerAttribute(type) as JsonArrayAttribute;
	}

	public static JsonDictionaryAttribute GetJsonDictionaryAttribute(Type type)
	{
		return GetJsonContainerAttribute(type) as JsonDictionaryAttribute;
	}

	public static DataContractAttribute GetDataContractAttribute(Type type)
	{
		Type type2 = type;
		while ((object)type2 != null)
		{
			DataContractAttribute attribute = CachedAttributeGetter<DataContractAttribute>.GetAttribute(type2.GetCustomAttributeProvider());
			if (attribute != null)
			{
				return attribute;
			}
			type2 = Newtonsoft.Json.Utilities.TypeExtensions.BaseType(type2);
		}
		return null;
	}

	public static DataMemberAttribute GetDataMemberAttribute(MemberInfo memberInfo)
	{
		if (Newtonsoft.Json.Utilities.TypeExtensions.MemberType(memberInfo) == MemberTypes.Field)
		{
			return CachedAttributeGetter<DataMemberAttribute>.GetAttribute(memberInfo.GetCustomAttributeProvider());
		}
		PropertyInfo propertyInfo = (PropertyInfo)memberInfo;
		DataMemberAttribute attribute = CachedAttributeGetter<DataMemberAttribute>.GetAttribute(propertyInfo.GetCustomAttributeProvider());
		if (attribute == null && propertyInfo.IsVirtual())
		{
			Type type = propertyInfo.DeclaringType;
			while (attribute == null && (object)type != null)
			{
				PropertyInfo propertyInfo2 = (PropertyInfo)ReflectionUtils.GetMemberInfoFromType(type, propertyInfo);
				if ((object)propertyInfo2 != null && propertyInfo2.IsVirtual())
				{
					attribute = CachedAttributeGetter<DataMemberAttribute>.GetAttribute(propertyInfo2.GetCustomAttributeProvider());
				}
				type = Newtonsoft.Json.Utilities.TypeExtensions.BaseType(type);
			}
		}
		return attribute;
	}

	public static MemberSerialization GetObjectMemberSerialization(Type objectType, bool ignoreSerializableAttribute)
	{
		JsonObjectAttribute jsonObjectAttribute = GetJsonObjectAttribute(objectType);
		if (jsonObjectAttribute != null)
		{
			return jsonObjectAttribute.MemberSerialization;
		}
		DataContractAttribute dataContractAttribute = GetDataContractAttribute(objectType);
		if (dataContractAttribute != null)
		{
			return MemberSerialization.OptIn;
		}
		return MemberSerialization.OptOut;
	}

	private static Type GetJsonConverterType(ICustomAttributeProvider attributeProvider)
	{
		return JsonConverterTypeCache.Get(attributeProvider);
	}

	private static Type GetJsonConverterTypeFromAttribute(ICustomAttributeProvider attributeProvider)
	{
		return GetAttribute<JsonConverterAttribute>(attributeProvider)?.ConverterType;
	}

	public static JsonConverter GetJsonConverter(ICustomAttributeProvider attributeProvider, Type targetConvertedType)
	{
		Type jsonConverterType = GetJsonConverterType(attributeProvider);
		if ((object)jsonConverterType != null)
		{
			return JsonConverterAttribute.CreateJsonConverterInstance(jsonConverterType);
		}
		return null;
	}

	public static TypeConverter GetTypeConverter(Type type)
	{
		Type typeConverterType = GetTypeConverterType(type);
		if ((object)typeConverterType != null)
		{
			return (TypeConverter)ReflectionUtils.CreateInstance(typeConverterType, new object[0]);
		}
		return null;
	}

	private static T GetAttribute<T>(Type type) where T : Attribute
	{
		T attribute = ReflectionUtils.GetAttribute<T>(type.GetCustomAttributeProvider(), inherit: true);
		if (attribute != null)
		{
			return attribute;
		}
		Type[] interfaces = type.GetInterfaces();
		foreach (Type o in interfaces)
		{
			attribute = ReflectionUtils.GetAttribute<T>(o.GetCustomAttributeProvider(), inherit: true);
			if (attribute != null)
			{
				return attribute;
			}
		}
		return null;
	}

	private static T GetAttribute<T>(MemberInfo memberInfo) where T : Attribute
	{
		T attribute = ReflectionUtils.GetAttribute<T>(memberInfo.GetCustomAttributeProvider(), inherit: true);
		if (attribute != null)
		{
			return attribute;
		}
		if ((object)memberInfo.DeclaringType != null)
		{
			Type[] interfaces = memberInfo.DeclaringType.GetInterfaces();
			foreach (Type targetType in interfaces)
			{
				MemberInfo memberInfoFromType = ReflectionUtils.GetMemberInfoFromType(targetType, memberInfo);
				if ((object)memberInfoFromType != null)
				{
					attribute = ReflectionUtils.GetAttribute<T>(memberInfoFromType.GetCustomAttributeProvider(), inherit: true);
					if (attribute != null)
					{
						return attribute;
					}
				}
			}
		}
		return null;
	}

	public static T GetAttribute<T>(ICustomAttributeProvider attributeProvider) where T : Attribute
	{
		object obj = null;
		obj = attributeProvider;
		if (obj is Type type)
		{
			return GetAttribute<T>(type);
		}
		if (obj is MemberInfo memberInfo)
		{
			return GetAttribute<T>(memberInfo);
		}
		return ReflectionUtils.GetAttribute<T>(attributeProvider, inherit: true);
	}
}
