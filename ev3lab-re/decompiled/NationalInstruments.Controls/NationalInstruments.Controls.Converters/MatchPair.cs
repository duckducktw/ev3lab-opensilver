using System;
using System.Diagnostics;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Converters;

[DebuggerDisplay("MatchPair: Value={Value}, Result={Result}")]
public sealed class MatchPair
{
	private readonly SingleItemCache<Type, object> _convertedValueCache;

	private readonly SingleItemCache<Type, object> _convertedResultCache;

	public object Value { get; set; }

	public object Result { get; set; }

	public MatchPair()
	{
		Func<Type, object> createItem = (Type type) => ConversionUtility.ConvertToType(Value, type);
		_convertedValueCache = new SingleItemCache<Type, object>(createItem);
		_convertedResultCache = new SingleItemCache<Type, object>((Type type) => ConversionUtility.ConvertToType(Result, type));
	}

	public object GetConvertedValue(object sourceValue)
	{
		Type type = ConversionUtility.GetType(sourceValue);
		return GetConvertedValue(type);
	}

	public object GetConvertedValue(Type valueType)
	{
		valueType.GuardParam("valueType").NotNull();
		return _convertedValueCache.GetItem(valueType);
	}

	public object GetConvertedResult(object sourceResult)
	{
		Type type = ConversionUtility.GetType(sourceResult);
		return GetConvertedResult(type);
	}

	public object GetConvertedResult(Type resultType)
	{
		resultType.GuardParam("resultType").NotNull();
		return _convertedResultCache.GetItem(resultType);
	}
}
