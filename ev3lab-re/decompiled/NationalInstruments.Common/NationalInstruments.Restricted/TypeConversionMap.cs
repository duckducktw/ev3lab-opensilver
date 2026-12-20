using System;
using System.ComponentModel;
using System.Globalization;
using NationalInstruments.Internal;

namespace NationalInstruments.Restricted;

[EditorBrowsable(EditorBrowsableState.Never)]
public class TypeConversionMap
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public delegate object ConversionHandler(object source, Type targetType);

	private Hashtable _conversionMap;

	private static readonly ConversionHandler DefaultConversionHandler = GenericDataHandler;

	public static ConversionHandler DefaultHandler => DefaultConversionHandler;

	public ConversionHandler this[Type sourceType, Type targetType] => (ConversionHandler)((Hashtable)_conversionMap[sourceType])[targetType];

	public TypeConversionMap()
	{
		_conversionMap = new Hashtable();
	}

	public void AddEntry(Type sourceType, Type targetType, ConversionHandler handler)
	{
		if (!_conversionMap.ContainsKey(sourceType))
		{
			_conversionMap.Add(sourceType, new Hashtable());
		}
		Hashtable hashtable = (Hashtable)_conversionMap[sourceType];
		if (!hashtable.ContainsKey(targetType))
		{
			hashtable.Add(targetType, handler);
		}
		else
		{
			hashtable[targetType] = handler;
		}
	}

	public void RemoveEntry(Type sourceType, Type targetType)
	{
		if (_conversionMap.ContainsKey(sourceType))
		{
			Hashtable hashtable = (Hashtable)_conversionMap[sourceType];
			if (hashtable.ContainsKey(targetType))
			{
				hashtable.Remove(targetType);
			}
		}
	}

	public bool HasEntry(Type sourceType, Type targetType)
	{
		if (!_conversionMap.ContainsKey(sourceType))
		{
			return false;
		}
		Hashtable hashtable = (Hashtable)_conversionMap[sourceType];
		return hashtable.ContainsKey(targetType);
	}

	private static object GenericDataHandler(object source, Type targetType)
	{
		return Convert.ChangeType(source, targetType, CultureInfo.InvariantCulture);
	}
}
