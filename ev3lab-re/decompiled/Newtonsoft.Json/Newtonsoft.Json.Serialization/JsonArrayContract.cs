using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization;

public class JsonArrayContract : JsonContainerContract
{
	private readonly bool _isCollectionItemTypeNullableType;

	private readonly Type _genericCollectionDefinitionType;

	private Type _genericWrapperType;

	private MethodCall<object, object> _genericWrapperCreator;

	public Type CollectionItemType { get; private set; }

	public bool IsMultidimensionalArray { get; private set; }

	public JsonArrayContract(Type underlyingType)
		: base(underlyingType)
	{
		ContractType = JsonContractType.Array;
		if (ReflectionUtils.ImplementsGenericDefinition(underlyingType, typeof(ICollection<>), out _genericCollectionDefinitionType))
		{
			CollectionItemType = _genericCollectionDefinitionType.GetGenericArguments()[0];
		}
		else if (Newtonsoft.Json.Utilities.TypeExtensions.IsGenericType(underlyingType) && (object)underlyingType.GetGenericTypeDefinition() == typeof(IEnumerable<>))
		{
			_genericCollectionDefinitionType = typeof(IEnumerable<>);
			CollectionItemType = underlyingType.GetGenericArguments()[0];
		}
		else
		{
			CollectionItemType = ReflectionUtils.GetCollectionItemType(UnderlyingType);
		}
		if ((object)CollectionItemType != null)
		{
			_isCollectionItemTypeNullableType = ReflectionUtils.IsNullableType(CollectionItemType);
		}
		if (IsTypeGenericCollectionInterface(UnderlyingType))
		{
			CreatedType = ReflectionUtils.MakeGenericType(typeof(List<>), CollectionItemType);
		}
		else if (IsTypeGenericSetnterface(UnderlyingType))
		{
			CreatedType = ReflectionUtils.MakeGenericType(typeof(HashSet<>), CollectionItemType);
		}
		IsMultidimensionalArray = UnderlyingType.IsArray && UnderlyingType.GetArrayRank() > 1;
	}

	internal IWrappedCollection CreateWrapper(object list)
	{
		if ((list is IList && ((object)CollectionItemType == null || !_isCollectionItemTypeNullableType)) || UnderlyingType.IsArray)
		{
			return new CollectionWrapper<object>((IList)list);
		}
		if ((object)_genericCollectionDefinitionType != null)
		{
			EnsureGenericWrapperCreator();
			return (IWrappedCollection)_genericWrapperCreator(null, list);
		}
		IList list2 = ((IEnumerable)list).Cast<object>().ToList();
		if ((object)CollectionItemType != null)
		{
			Array array = Array.CreateInstance(CollectionItemType, list2.Count);
			for (int i = 0; i < list2.Count; i++)
			{
				array.SetValue(list2[i], i);
			}
			list2 = array;
		}
		return new CollectionWrapper<object>(list2);
	}

	private void EnsureGenericWrapperCreator()
	{
		if (_genericWrapperCreator == null)
		{
			_genericWrapperType = ReflectionUtils.MakeGenericType(typeof(CollectionWrapper<>), CollectionItemType);
			Type type = ((!ReflectionUtils.InheritsGenericDefinition(_genericCollectionDefinitionType, typeof(List<>)) && (object)_genericCollectionDefinitionType.GetGenericTypeDefinition() != typeof(IEnumerable<>)) ? _genericCollectionDefinitionType : ReflectionUtils.MakeGenericType(typeof(ICollection<>), CollectionItemType));
			ConstructorInfo constructor = _genericWrapperType.GetConstructor(new Type[1] { type });
			_genericWrapperCreator = JsonTypeReflector.ReflectionDelegateFactory.CreateMethodCall<object>(constructor);
		}
	}

	private bool IsTypeGenericCollectionInterface(Type type)
	{
		if (!Newtonsoft.Json.Utilities.TypeExtensions.IsGenericType(type))
		{
			return false;
		}
		Type genericTypeDefinition = type.GetGenericTypeDefinition();
		if ((object)genericTypeDefinition != typeof(IList<>) && (object)genericTypeDefinition != typeof(ICollection<>))
		{
			return (object)genericTypeDefinition == typeof(IEnumerable<>);
		}
		return true;
	}

	private bool IsTypeGenericSetnterface(Type type)
	{
		if (!Newtonsoft.Json.Utilities.TypeExtensions.IsGenericType(type))
		{
			return false;
		}
		Type genericTypeDefinition = type.GetGenericTypeDefinition();
		return (object)genericTypeDefinition == typeof(ISet<>);
	}
}
