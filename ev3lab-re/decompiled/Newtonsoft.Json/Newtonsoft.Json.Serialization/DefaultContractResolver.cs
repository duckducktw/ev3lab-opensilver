using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Dynamic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization;

public class DefaultContractResolver : IContractResolver
{
	private static readonly IContractResolver _instance = new DefaultContractResolver(shareCache: true);

	private static readonly IList<JsonConverter> BuiltInConverters = new List<JsonConverter>
	{
		new ExpandoObjectConverter(),
		new KeyValuePairConverter(),
		new BsonObjectIdConverter()
	};

	private static Dictionary<ResolverContractKey, JsonContract> _sharedContractCache;

	private static readonly object _typeContractCacheLock = new object();

	private Dictionary<ResolverContractKey, JsonContract> _instanceContractCache;

	private readonly bool _sharedCache;

	internal static IContractResolver Instance => _instance;

	public bool DynamicCodeGeneration => JsonTypeReflector.DynamicCodeGeneration;

	public BindingFlags DefaultMembersSearchFlags { get; set; }

	public bool SerializeCompilerGeneratedMembers { get; set; }

	public DefaultContractResolver()
		: this(shareCache: false)
	{
	}

	public DefaultContractResolver(bool shareCache)
	{
		DefaultMembersSearchFlags = BindingFlags.Instance | BindingFlags.Public;
		_sharedCache = shareCache;
	}

	private Dictionary<ResolverContractKey, JsonContract> GetCache()
	{
		if (_sharedCache)
		{
			return _sharedContractCache;
		}
		return _instanceContractCache;
	}

	private void UpdateCache(Dictionary<ResolverContractKey, JsonContract> cache)
	{
		if (_sharedCache)
		{
			_sharedContractCache = cache;
		}
		else
		{
			_instanceContractCache = cache;
		}
	}

	public virtual JsonContract ResolveContract(Type type)
	{
		if ((object)type == null)
		{
			throw new ArgumentNullException("type");
		}
		ResolverContractKey key = new ResolverContractKey(GetType(), type);
		Dictionary<ResolverContractKey, JsonContract> cache = GetCache();
		if (cache == null || !cache.TryGetValue(key, out var value))
		{
			value = CreateContract(type);
			lock (_typeContractCacheLock)
			{
				cache = GetCache();
				Dictionary<ResolverContractKey, JsonContract> dictionary = ((cache != null) ? new Dictionary<ResolverContractKey, JsonContract>(cache) : new Dictionary<ResolverContractKey, JsonContract>());
				dictionary[key] = value;
				UpdateCache(dictionary);
			}
		}
		return value;
	}

	protected virtual List<MemberInfo> GetSerializableMembers(Type objectType)
	{
		bool ignoreSerializableAttribute = true;
		MemberSerialization objectMemberSerialization = JsonTypeReflector.GetObjectMemberSerialization(objectType, ignoreSerializableAttribute);
		List<MemberInfo> list = (from m in ReflectionUtils.GetFieldsAndProperties(objectType, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
			where !ReflectionUtils.IsIndexedProperty(m)
			select m).ToList();
		List<MemberInfo> list2 = new List<MemberInfo>();
		if (objectMemberSerialization != MemberSerialization.Fields)
		{
			DataContractAttribute dataContractAttribute = JsonTypeReflector.GetDataContractAttribute(objectType);
			List<MemberInfo> list3 = (from m in ReflectionUtils.GetFieldsAndProperties(objectType, DefaultMembersSearchFlags)
				where !ReflectionUtils.IsIndexedProperty(m)
				select m).ToList();
			foreach (MemberInfo item in list)
			{
				if (SerializeCompilerGeneratedMembers || !item.IsDefined(typeof(CompilerGeneratedAttribute), inherit: true))
				{
					if (list3.Contains(item))
					{
						list2.Add(item);
					}
					else if (JsonTypeReflector.GetAttribute<JsonPropertyAttribute>(item.GetCustomAttributeProvider()) != null)
					{
						list2.Add(item);
					}
					else if (dataContractAttribute != null && JsonTypeReflector.GetAttribute<DataMemberAttribute>(item.GetCustomAttributeProvider()) != null)
					{
						list2.Add(item);
					}
					else if (objectMemberSerialization == MemberSerialization.Fields && Newtonsoft.Json.Utilities.TypeExtensions.MemberType(item) == MemberTypes.Field)
					{
						list2.Add(item);
					}
				}
			}
		}
		else
		{
			foreach (MemberInfo item2 in list)
			{
				if (Newtonsoft.Json.Utilities.TypeExtensions.MemberType(item2) == MemberTypes.Field)
				{
					list2.Add(item2);
				}
			}
		}
		return list2;
	}

	protected virtual JsonObjectContract CreateObjectContract(Type objectType)
	{
		JsonObjectContract jsonObjectContract = new JsonObjectContract(objectType);
		InitializeContract(jsonObjectContract);
		bool ignoreSerializableAttribute = true;
		jsonObjectContract.MemberSerialization = JsonTypeReflector.GetObjectMemberSerialization(jsonObjectContract.NonNullableUnderlyingType, ignoreSerializableAttribute);
		jsonObjectContract.Properties.AddRange(CreateProperties(jsonObjectContract.NonNullableUnderlyingType, jsonObjectContract.MemberSerialization));
		JsonObjectAttribute jsonObjectAttribute = JsonTypeReflector.GetJsonObjectAttribute(jsonObjectContract.NonNullableUnderlyingType);
		if (jsonObjectAttribute != null)
		{
			jsonObjectContract.ItemRequired = jsonObjectAttribute._itemRequired;
		}
		ConstructorInfo attributeConstructor = GetAttributeConstructor(jsonObjectContract.NonNullableUnderlyingType);
		if ((object)attributeConstructor != null)
		{
			jsonObjectContract.OverrideConstructor = attributeConstructor;
			jsonObjectContract.ConstructorParameters.AddRange(CreateConstructorParameters(attributeConstructor, jsonObjectContract.Properties));
		}
		else if (jsonObjectContract.MemberSerialization != MemberSerialization.Fields && (jsonObjectContract.DefaultCreator == null || jsonObjectContract.DefaultCreatorNonPublic))
		{
			ConstructorInfo parametrizedConstructor = GetParametrizedConstructor(jsonObjectContract.NonNullableUnderlyingType);
			if ((object)parametrizedConstructor != null)
			{
				jsonObjectContract.ParametrizedConstructor = parametrizedConstructor;
				jsonObjectContract.ConstructorParameters.AddRange(CreateConstructorParameters(parametrizedConstructor, jsonObjectContract.Properties));
			}
		}
		return jsonObjectContract;
	}

	private ConstructorInfo GetAttributeConstructor(Type objectType)
	{
		IList<ConstructorInfo> list = (from c in objectType.GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
			where c.IsDefined(typeof(JsonConstructorAttribute), inherit: true)
			select c).ToList();
		if (list.Count > 1)
		{
			throw new JsonException("Multiple constructors with the JsonConstructorAttribute.");
		}
		if (list.Count == 1)
		{
			return list[0];
		}
		if ((object)objectType == typeof(Version))
		{
			return objectType.GetConstructor(new Type[4]
			{
				typeof(int),
				typeof(int),
				typeof(int),
				typeof(int)
			});
		}
		return null;
	}

	private ConstructorInfo GetParametrizedConstructor(Type objectType)
	{
		IList<ConstructorInfo> list = objectType.GetConstructors(BindingFlags.Instance | BindingFlags.Public).ToList();
		if (list.Count == 1)
		{
			return list[0];
		}
		return null;
	}

	protected virtual IList<JsonProperty> CreateConstructorParameters(ConstructorInfo constructor, JsonPropertyCollection memberProperties)
	{
		ParameterInfo[] parameters = constructor.GetParameters();
		JsonPropertyCollection jsonPropertyCollection = new JsonPropertyCollection(constructor.DeclaringType);
		ParameterInfo[] array = parameters;
		foreach (ParameterInfo parameterInfo in array)
		{
			JsonProperty jsonProperty = ((parameterInfo.Name != null) ? memberProperties.GetClosestMatchProperty(parameterInfo.Name) : null);
			if (jsonProperty != null && (object)jsonProperty.PropertyType != parameterInfo.ParameterType)
			{
				jsonProperty = null;
			}
			JsonProperty jsonProperty2 = CreatePropertyFromConstructorParameter(jsonProperty, parameterInfo);
			if (jsonProperty2 != null)
			{
				jsonPropertyCollection.AddProperty(jsonProperty2);
			}
		}
		return jsonPropertyCollection;
	}

	protected virtual JsonProperty CreatePropertyFromConstructorParameter(JsonProperty matchingMemberProperty, ParameterInfo parameterInfo)
	{
		JsonProperty jsonProperty = new JsonProperty();
		jsonProperty.PropertyType = parameterInfo.ParameterType;
		SetPropertySettingsFromAttributes(jsonProperty, parameterInfo.GetCustomAttributeProvider(), parameterInfo.Name, parameterInfo.Member.DeclaringType, MemberSerialization.OptOut, out var _);
		jsonProperty.Readable = false;
		jsonProperty.Writable = true;
		if (matchingMemberProperty != null)
		{
			jsonProperty.PropertyName = ((jsonProperty.PropertyName != parameterInfo.Name) ? jsonProperty.PropertyName : matchingMemberProperty.PropertyName);
			jsonProperty.Converter = jsonProperty.Converter ?? matchingMemberProperty.Converter;
			jsonProperty.MemberConverter = jsonProperty.MemberConverter ?? matchingMemberProperty.MemberConverter;
			if (!jsonProperty._hasExplicitDefaultValue && matchingMemberProperty._hasExplicitDefaultValue)
			{
				jsonProperty.DefaultValue = matchingMemberProperty.DefaultValue;
			}
			jsonProperty._required = jsonProperty._required ?? matchingMemberProperty._required;
			jsonProperty.IsReference = jsonProperty.IsReference ?? matchingMemberProperty.IsReference;
			jsonProperty.NullValueHandling = jsonProperty.NullValueHandling ?? matchingMemberProperty.NullValueHandling;
			jsonProperty.DefaultValueHandling = jsonProperty.DefaultValueHandling ?? matchingMemberProperty.DefaultValueHandling;
			jsonProperty.ReferenceLoopHandling = jsonProperty.ReferenceLoopHandling ?? matchingMemberProperty.ReferenceLoopHandling;
			jsonProperty.ObjectCreationHandling = jsonProperty.ObjectCreationHandling ?? matchingMemberProperty.ObjectCreationHandling;
			jsonProperty.TypeNameHandling = jsonProperty.TypeNameHandling ?? matchingMemberProperty.TypeNameHandling;
		}
		return jsonProperty;
	}

	protected virtual JsonConverter ResolveContractConverter(Type objectType)
	{
		return JsonTypeReflector.GetJsonConverter(objectType.GetCustomAttributeProvider(), objectType);
	}

	private Func<object> GetDefaultCreator(Type createdType)
	{
		return JsonTypeReflector.ReflectionDelegateFactory.CreateDefaultConstructor<object>(createdType);
	}

	private void InitializeContract(JsonContract contract)
	{
		JsonContainerAttribute jsonContainerAttribute = JsonTypeReflector.GetJsonContainerAttribute(contract.NonNullableUnderlyingType);
		if (jsonContainerAttribute != null)
		{
			contract.IsReference = jsonContainerAttribute._isReference;
		}
		else
		{
			DataContractAttribute dataContractAttribute = JsonTypeReflector.GetDataContractAttribute(contract.NonNullableUnderlyingType);
			if (dataContractAttribute != null && dataContractAttribute.IsReference)
			{
				contract.IsReference = true;
			}
		}
		contract.Converter = ResolveContractConverter(contract.NonNullableUnderlyingType);
		contract.InternalConverter = JsonSerializer.GetMatchingConverter(BuiltInConverters, contract.NonNullableUnderlyingType);
		if (ReflectionUtils.HasDefaultConstructor(contract.CreatedType, nonPublic: true) || Newtonsoft.Json.Utilities.TypeExtensions.IsValueType(contract.CreatedType))
		{
			contract.DefaultCreator = GetDefaultCreator(contract.CreatedType);
			contract.DefaultCreatorNonPublic = !Newtonsoft.Json.Utilities.TypeExtensions.IsValueType(contract.CreatedType) && (object)ReflectionUtils.GetDefaultConstructor(contract.CreatedType) == null;
		}
		ResolveCallbackMethods(contract, contract.NonNullableUnderlyingType);
	}

	private void ResolveCallbackMethods(JsonContract contract, Type t)
	{
		if ((object)Newtonsoft.Json.Utilities.TypeExtensions.BaseType(t) != null)
		{
			ResolveCallbackMethods(contract, Newtonsoft.Json.Utilities.TypeExtensions.BaseType(t));
		}
		GetCallbackMethodsForType(t, out var onSerializing, out var onSerialized, out var onDeserializing, out var onDeserialized, out var onError);
		if ((object)onSerializing != null)
		{
			contract.OnSerializing = onSerializing;
		}
		if ((object)onSerialized != null)
		{
			contract.OnSerialized = onSerialized;
		}
		if ((object)onDeserializing != null)
		{
			contract.OnDeserializing = onDeserializing;
		}
		if ((object)onDeserialized != null)
		{
			contract.OnDeserialized = onDeserialized;
		}
		if ((object)onError != null)
		{
			contract.OnError = onError;
		}
	}

	private void GetCallbackMethodsForType(Type type, out MethodInfo onSerializing, out MethodInfo onSerialized, out MethodInfo onDeserializing, out MethodInfo onDeserialized, out MethodInfo onError)
	{
		onSerializing = null;
		onSerialized = null;
		onDeserializing = null;
		onDeserialized = null;
		onError = null;
		MethodInfo[] methods = type.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (MethodInfo methodInfo in methods)
		{
			if (!methodInfo.ContainsGenericParameters)
			{
				Type prevAttributeType = null;
				ParameterInfo[] parameters = methodInfo.GetParameters();
				if (IsValidCallback(methodInfo, parameters, typeof(OnSerializingAttribute), onSerializing, ref prevAttributeType))
				{
					onSerializing = methodInfo;
				}
				if (IsValidCallback(methodInfo, parameters, typeof(OnSerializedAttribute), onSerialized, ref prevAttributeType))
				{
					onSerialized = methodInfo;
				}
				if (IsValidCallback(methodInfo, parameters, typeof(OnDeserializingAttribute), onDeserializing, ref prevAttributeType))
				{
					onDeserializing = methodInfo;
				}
				if (IsValidCallback(methodInfo, parameters, typeof(OnDeserializedAttribute), onDeserialized, ref prevAttributeType))
				{
					onDeserialized = methodInfo;
				}
				if (IsValidCallback(methodInfo, parameters, typeof(OnErrorAttribute), onError, ref prevAttributeType))
				{
					onError = methodInfo;
				}
			}
		}
	}

	protected virtual JsonDictionaryContract CreateDictionaryContract(Type objectType)
	{
		JsonDictionaryContract jsonDictionaryContract = new JsonDictionaryContract(objectType);
		InitializeContract(jsonDictionaryContract);
		jsonDictionaryContract.PropertyNameResolver = ResolvePropertyName;
		return jsonDictionaryContract;
	}

	protected virtual JsonArrayContract CreateArrayContract(Type objectType)
	{
		JsonArrayContract jsonArrayContract = new JsonArrayContract(objectType);
		InitializeContract(jsonArrayContract);
		return jsonArrayContract;
	}

	protected virtual JsonPrimitiveContract CreatePrimitiveContract(Type objectType)
	{
		JsonPrimitiveContract jsonPrimitiveContract = new JsonPrimitiveContract(objectType);
		InitializeContract(jsonPrimitiveContract);
		return jsonPrimitiveContract;
	}

	protected virtual JsonLinqContract CreateLinqContract(Type objectType)
	{
		JsonLinqContract jsonLinqContract = new JsonLinqContract(objectType);
		InitializeContract(jsonLinqContract);
		return jsonLinqContract;
	}

	protected virtual JsonDynamicContract CreateDynamicContract(Type objectType)
	{
		JsonDynamicContract jsonDynamicContract = new JsonDynamicContract(objectType);
		InitializeContract(jsonDynamicContract);
		jsonDynamicContract.PropertyNameResolver = ResolvePropertyName;
		jsonDynamicContract.Properties.AddRange(CreateProperties(objectType, MemberSerialization.OptOut));
		return jsonDynamicContract;
	}

	protected virtual JsonStringContract CreateStringContract(Type objectType)
	{
		JsonStringContract jsonStringContract = new JsonStringContract(objectType);
		InitializeContract(jsonStringContract);
		return jsonStringContract;
	}

	protected virtual JsonContract CreateContract(Type objectType)
	{
		Type type = ReflectionUtils.EnsureNotNullableType(objectType);
		if (JsonConvert.IsJsonPrimitiveType(type))
		{
			return CreatePrimitiveContract(objectType);
		}
		if (JsonTypeReflector.GetJsonObjectAttribute(type) != null)
		{
			return CreateObjectContract(objectType);
		}
		if (JsonTypeReflector.GetJsonArrayAttribute(type) != null)
		{
			return CreateArrayContract(objectType);
		}
		if (JsonTypeReflector.GetJsonDictionaryAttribute(type) != null)
		{
			return CreateDictionaryContract(objectType);
		}
		if ((object)type == typeof(JToken) || type.IsSubclassOf(typeof(JToken)))
		{
			return CreateLinqContract(objectType);
		}
		if (CollectionUtils.IsDictionaryType(type))
		{
			return CreateDictionaryContract(objectType);
		}
		if (typeof(IEnumerable).IsAssignableFrom(type))
		{
			return CreateArrayContract(objectType);
		}
		if (CanConvertToString(type))
		{
			return CreateStringContract(objectType);
		}
		if (typeof(IDynamicMetaObjectProvider).IsAssignableFrom(type))
		{
			return CreateDynamicContract(objectType);
		}
		return CreateObjectContract(objectType);
	}

	internal static bool CanConvertToString(Type type)
	{
		TypeConverter converter = ConvertUtils.GetConverter(type);
		if (converter != null && (object)converter.GetType() != typeof(TypeConverter) && converter.CanConvertTo(typeof(string)))
		{
			return true;
		}
		if ((object)type == typeof(Type) || type.IsSubclassOf(typeof(Type)))
		{
			return true;
		}
		if ((object)type == typeof(Guid) || (object)type == typeof(Uri) || (object)type == typeof(TimeSpan))
		{
			return true;
		}
		return false;
	}

	private static bool IsValidCallback(MethodInfo method, ParameterInfo[] parameters, Type attributeType, MethodInfo currentCallback, ref Type prevAttributeType)
	{
		if (!method.IsDefined(attributeType, inherit: false))
		{
			return false;
		}
		if ((object)currentCallback != null)
		{
			throw new JsonException("Invalid attribute. Both '{0}' and '{1}' in type '{2}' have '{3}'.".FormatWith(CultureInfo.InvariantCulture, method, currentCallback, GetClrTypeFullName(method.DeclaringType), attributeType));
		}
		if ((object)prevAttributeType != null)
		{
			throw new JsonException("Invalid Callback. Method '{3}' in type '{2}' has both '{0}' and '{1}'.".FormatWith(CultureInfo.InvariantCulture, prevAttributeType, attributeType, GetClrTypeFullName(method.DeclaringType), method));
		}
		if (method.IsVirtual)
		{
			throw new JsonException("Virtual Method '{0}' of type '{1}' cannot be marked with '{2}' attribute.".FormatWith(CultureInfo.InvariantCulture, method, GetClrTypeFullName(method.DeclaringType), attributeType));
		}
		if ((object)method.ReturnType != typeof(void))
		{
			throw new JsonException("Serialization Callback '{1}' in type '{0}' must return void.".FormatWith(CultureInfo.InvariantCulture, GetClrTypeFullName(method.DeclaringType), method));
		}
		if ((object)attributeType == typeof(OnErrorAttribute))
		{
			if (parameters == null || parameters.Length != 2 || (object)parameters[0].ParameterType != typeof(StreamingContext) || (object)parameters[1].ParameterType != typeof(ErrorContext))
			{
				throw new JsonException("Serialization Error Callback '{1}' in type '{0}' must have two parameters of type '{2}' and '{3}'.".FormatWith(CultureInfo.InvariantCulture, GetClrTypeFullName(method.DeclaringType), method, typeof(StreamingContext), typeof(ErrorContext)));
			}
		}
		else if (parameters == null || parameters.Length != 1 || (object)parameters[0].ParameterType != typeof(StreamingContext))
		{
			throw new JsonException("Serialization Callback '{1}' in type '{0}' must have a single parameter of type '{2}'.".FormatWith(CultureInfo.InvariantCulture, GetClrTypeFullName(method.DeclaringType), method, typeof(StreamingContext)));
		}
		prevAttributeType = attributeType;
		return true;
	}

	internal static string GetClrTypeFullName(Type type)
	{
		if (Newtonsoft.Json.Utilities.TypeExtensions.IsGenericTypeDefinition(type) || !Newtonsoft.Json.Utilities.TypeExtensions.ContainsGenericParameters(type))
		{
			return type.FullName;
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2] { type.Namespace, type.Name });
	}

	protected virtual IList<JsonProperty> CreateProperties(Type type, MemberSerialization memberSerialization)
	{
		List<MemberInfo> serializableMembers = GetSerializableMembers(type);
		if (serializableMembers == null)
		{
			throw new JsonSerializationException("Null collection of seralizable members returned.");
		}
		JsonPropertyCollection jsonPropertyCollection = new JsonPropertyCollection(type);
		foreach (MemberInfo item in serializableMembers)
		{
			JsonProperty jsonProperty = CreateProperty(item, memberSerialization);
			if (jsonProperty != null)
			{
				jsonPropertyCollection.AddProperty(jsonProperty);
			}
		}
		return jsonPropertyCollection.OrderBy((JsonProperty p) => p.Order ?? (-1)).ToList();
	}

	protected virtual IValueProvider CreateMemberValueProvider(MemberInfo member)
	{
		return new ReflectionValueProvider(member);
	}

	protected virtual JsonProperty CreateProperty(MemberInfo member, MemberSerialization memberSerialization)
	{
		JsonProperty jsonProperty = new JsonProperty();
		jsonProperty.PropertyType = ReflectionUtils.GetMemberUnderlyingType(member);
		jsonProperty.DeclaringType = member.DeclaringType;
		jsonProperty.ValueProvider = CreateMemberValueProvider(member);
		SetPropertySettingsFromAttributes(jsonProperty, member.GetCustomAttributeProvider(), member.Name, member.DeclaringType, memberSerialization, out var allowNonPublicAccess);
		if (memberSerialization != MemberSerialization.Fields)
		{
			jsonProperty.Readable = ReflectionUtils.CanReadMemberValue(member, allowNonPublicAccess);
			jsonProperty.Writable = ReflectionUtils.CanSetMemberValue(member, allowNonPublicAccess, jsonProperty.HasMemberAttribute);
		}
		else
		{
			jsonProperty.Readable = true;
			jsonProperty.Writable = true;
		}
		jsonProperty.ShouldSerialize = CreateShouldSerializeTest(member);
		SetIsSpecifiedActions(jsonProperty, member, allowNonPublicAccess);
		return jsonProperty;
	}

	private void SetPropertySettingsFromAttributes(JsonProperty property, ICustomAttributeProvider attributeProvider, string name, Type declaringType, MemberSerialization memberSerialization, out bool allowNonPublicAccess)
	{
		DataContractAttribute dataContractAttribute = JsonTypeReflector.GetDataContractAttribute(declaringType);
		MemberInfo memberInfo = null;
		memberInfo = attributeProvider as MemberInfo;
		DataMemberAttribute dataMemberAttribute = ((dataContractAttribute == null || (object)memberInfo == null) ? null : JsonTypeReflector.GetDataMemberAttribute(memberInfo));
		JsonPropertyAttribute attribute = JsonTypeReflector.GetAttribute<JsonPropertyAttribute>(attributeProvider);
		if (attribute != null)
		{
			property.HasMemberAttribute = true;
		}
		string propertyName;
		if (attribute != null && attribute.PropertyName != null)
		{
			propertyName = attribute.PropertyName;
		}
		else
		{
			propertyName = ((dataMemberAttribute == null || dataMemberAttribute.Name == null) ? name : dataMemberAttribute.Name);
		}
		property.PropertyName = ResolvePropertyName(propertyName);
		property.UnderlyingName = name;
		bool flag = false;
		if (attribute != null)
		{
			property._required = attribute._required;
			property.Order = attribute._order;
			property.DefaultValueHandling = attribute._defaultValueHandling;
			flag = true;
		}
		else if (dataMemberAttribute != null)
		{
			property._required = (dataMemberAttribute.IsRequired ? Required.AllowNull : Required.Default);
			property.Order = ((dataMemberAttribute.Order != -1) ? new int?(dataMemberAttribute.Order) : ((int?)null));
			property.DefaultValueHandling = ((!dataMemberAttribute.EmitDefaultValue) ? new DefaultValueHandling?(DefaultValueHandling.Ignore) : ((DefaultValueHandling?)null));
			flag = true;
		}
		bool flag2 = JsonTypeReflector.GetAttribute<JsonIgnoreAttribute>(attributeProvider) != null;
		if (memberSerialization != MemberSerialization.OptIn)
		{
			bool flag3 = false;
			flag3 = JsonTypeReflector.GetAttribute<IgnoreDataMemberAttribute>(attributeProvider) != null;
			property.Ignored = flag2 || flag3;
		}
		else
		{
			property.Ignored = flag2 || !flag;
		}
		property.Converter = JsonTypeReflector.GetJsonConverter(attributeProvider, property.PropertyType);
		property.MemberConverter = JsonTypeReflector.GetJsonConverter(attributeProvider, property.PropertyType);
		DefaultValueAttribute attribute2 = JsonTypeReflector.GetAttribute<DefaultValueAttribute>(attributeProvider);
		if (attribute2 != null)
		{
			property.DefaultValue = attribute2.Value;
		}
		property.NullValueHandling = attribute?._nullValueHandling;
		property.ReferenceLoopHandling = attribute?._referenceLoopHandling;
		property.ObjectCreationHandling = attribute?._objectCreationHandling;
		property.TypeNameHandling = attribute?._typeNameHandling;
		property.IsReference = attribute?._isReference;
		property.ItemIsReference = attribute?._itemIsReference;
		property.ItemConverter = ((attribute != null && (object)attribute.ItemConverterType != null) ? JsonConverterAttribute.CreateJsonConverterInstance(attribute.ItemConverterType) : null);
		property.ItemReferenceLoopHandling = attribute?._itemReferenceLoopHandling;
		property.ItemTypeNameHandling = attribute?._itemTypeNameHandling;
		allowNonPublicAccess = false;
		if ((DefaultMembersSearchFlags & BindingFlags.NonPublic) == BindingFlags.NonPublic)
		{
			allowNonPublicAccess = true;
		}
		if (attribute != null)
		{
			allowNonPublicAccess = true;
		}
		if (memberSerialization == MemberSerialization.Fields)
		{
			allowNonPublicAccess = true;
		}
		if (dataMemberAttribute != null)
		{
			allowNonPublicAccess = true;
			property.HasMemberAttribute = true;
		}
	}

	private Predicate<object> CreateShouldSerializeTest(MemberInfo member)
	{
		MethodInfo method = member.DeclaringType.GetMethod("ShouldSerialize" + member.Name, ReflectionUtils.EmptyTypes);
		if ((object)method == null || (object)method.ReturnType != typeof(bool))
		{
			return null;
		}
		MethodCall<object, object> shouldSerializeCall = JsonTypeReflector.ReflectionDelegateFactory.CreateMethodCall<object>(method);
		return (object o) => (bool)shouldSerializeCall(o, new object[0]);
	}

	private void SetIsSpecifiedActions(JsonProperty property, MemberInfo member, bool allowNonPublicAccess)
	{
		MemberInfo memberInfo = member.DeclaringType.GetProperty(member.Name + "Specified");
		if ((object)memberInfo == null)
		{
			memberInfo = member.DeclaringType.GetField(member.Name + "Specified");
		}
		if ((object)memberInfo != null && (object)ReflectionUtils.GetMemberUnderlyingType(memberInfo) == typeof(bool))
		{
			Func<object, object> specifiedPropertyGet = JsonTypeReflector.ReflectionDelegateFactory.CreateGet<object>(memberInfo);
			property.GetIsSpecified = (object o) => (bool)specifiedPropertyGet(o);
			if (ReflectionUtils.CanSetMemberValue(memberInfo, allowNonPublicAccess, canSetReadOnly: false))
			{
				property.SetIsSpecified = JsonTypeReflector.ReflectionDelegateFactory.CreateSet<object>(memberInfo);
			}
		}
	}

	protected internal virtual string ResolvePropertyName(string propertyName)
	{
		return propertyName;
	}

	public string GetResolvedPropertyName(string propertyName)
	{
		return ResolvePropertyName(propertyName);
	}
}
