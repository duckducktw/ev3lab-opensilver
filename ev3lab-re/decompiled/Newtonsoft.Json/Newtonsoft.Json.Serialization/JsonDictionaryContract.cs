using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization;

public class JsonDictionaryContract : JsonContainerContract
{
	private readonly bool _isDictionaryValueTypeNullableType;

	private readonly Type _genericCollectionDefinitionType;

	private Type _genericWrapperType;

	private MethodCall<object, object> _genericWrapperCreator;

	public Func<string, string> PropertyNameResolver { get; set; }

	public Type DictionaryKeyType { get; private set; }

	public Type DictionaryValueType { get; private set; }

	internal JsonContract KeyContract { get; set; }

	public JsonDictionaryContract(Type underlyingType)
		: base(underlyingType)
	{
		ContractType = JsonContractType.Dictionary;
		Type keyType;
		Type valueType;
		if (ReflectionUtils.ImplementsGenericDefinition(underlyingType, typeof(IDictionary<, >), out _genericCollectionDefinitionType))
		{
			keyType = _genericCollectionDefinitionType.GetGenericArguments()[0];
			valueType = _genericCollectionDefinitionType.GetGenericArguments()[1];
		}
		else
		{
			ReflectionUtils.GetDictionaryKeyValueTypes(UnderlyingType, out keyType, out valueType);
		}
		DictionaryKeyType = keyType;
		DictionaryValueType = valueType;
		if ((object)DictionaryValueType != null)
		{
			_isDictionaryValueTypeNullableType = ReflectionUtils.IsNullableType(DictionaryValueType);
		}
		if (IsTypeGenericDictionaryInterface(UnderlyingType))
		{
			CreatedType = ReflectionUtils.MakeGenericType(typeof(Dictionary<, >), keyType, valueType);
		}
		else if ((object)UnderlyingType == typeof(IDictionary))
		{
			CreatedType = typeof(Dictionary<object, object>);
		}
	}

	internal IWrappedDictionary CreateWrapper(object dictionary)
	{
		if (dictionary is IDictionary && ((object)DictionaryValueType == null || !_isDictionaryValueTypeNullableType))
		{
			return new DictionaryWrapper<object, object>((IDictionary)dictionary);
		}
		if (_genericWrapperCreator == null)
		{
			_genericWrapperType = ReflectionUtils.MakeGenericType(typeof(DictionaryWrapper<, >), DictionaryKeyType, DictionaryValueType);
			ConstructorInfo constructor = _genericWrapperType.GetConstructor(new Type[1] { _genericCollectionDefinitionType });
			_genericWrapperCreator = JsonTypeReflector.ReflectionDelegateFactory.CreateMethodCall<object>(constructor);
		}
		return (IWrappedDictionary)_genericWrapperCreator(null, dictionary);
	}

	private bool IsTypeGenericDictionaryInterface(Type type)
	{
		if (!Newtonsoft.Json.Utilities.TypeExtensions.IsGenericType(type))
		{
			return false;
		}
		Type genericTypeDefinition = type.GetGenericTypeDefinition();
		return (object)genericTypeDefinition == typeof(IDictionary<, >);
	}
}
