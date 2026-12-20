using System;
using System.Windows.Media;
using NationalInstruments.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments;

public sealed class DataConverter
{
	private const int TimeConversionFactor = 10000000;

	private static readonly TypeConversionMap ConversionMap;

	private static readonly TypeConversionMap.ConversionHandler ToComplexDoubleHandler;

	private static readonly TypeConversionMap.ConversionHandler ToComplexInt16Handler;

	private static readonly TypeConversionMap.ConversionHandler FromDateTimeHandler;

	private static readonly TypeConversionMap.ConversionHandler FromDateTimeArrayHandler;

	private static readonly TypeConversionMap.ConversionHandler ToDateTimeHandler;

	private static readonly TypeConversionMap.ConversionHandler FromTimeSpanHandler;

	private static readonly TypeConversionMap.ConversionHandler FromTimeSpanArrayHandler;

	private static readonly TypeConversionMap.ConversionHandler ToTimeSpanHandler;

	private static readonly TypeConversionMap.ConversionHandler FromColorHandler;

	private static readonly TypeConversionMap.ConversionHandler ToColorHandler;

	private static readonly TypeConversionMap.ConversionHandler ToDoubleArrayHandler;

	private static readonly TypeConversionMap.ConversionHandler ToGenericAnalogWaveformHandler;

	private static readonly TypeConversionMap.ConversionHandler ToGenericAnalogWaveformArrayHandler;

	internal static readonly double MaxDoubleDateTimeValue;

	static DataConverter()
	{
		ToComplexDoubleHandler = ConvertToComplexDoubleHandler;
		ToComplexInt16Handler = ConvertToComplexInt16Handler;
		FromDateTimeHandler = ConvertFromDateTimeHandler;
		FromDateTimeArrayHandler = ConvertFromDateTimeArrayHandler;
		ToDateTimeHandler = ConvertToDateTimeHandler;
		FromTimeSpanHandler = ConvertFromTimeSpanHandler;
		FromTimeSpanArrayHandler = ConvertFromTimeSpanArrayHandler;
		ToTimeSpanHandler = ConvertToTimeSpanHandler;
		FromColorHandler = ConvertFromColorHandler;
		ToColorHandler = ConvertToColorHandler;
		ToDoubleArrayHandler = ConvertToDoubleArrayHandler;
		ToGenericAnalogWaveformHandler = ConvertToGenericAnalogWaveformHandler;
		ToGenericAnalogWaveformArrayHandler = ConvertToGenericAnalogWaveformArrayHandler;
		DateTime maxValue = DateTime.MaxValue;
		MaxDoubleDateTimeValue = (double)maxValue.Ticks / 10000000.0 - 1.0;
		ConversionMap = new TypeConversionMap();
		AddBooleanEntries();
		AddByteEntries();
		AddCharEntries();
		AddDateTimeEntries();
		AddDecimalEntries();
		AddDoubleEntries();
		AddInt16Entries();
		AddInt32Entries();
		AddInt64Entries();
		AddSByteEntries();
		AddSingleEntries();
		AddStringEntries();
		AddTimeSpanEntries();
		AddUInt16Entries();
		AddUInt32Entries();
		AddUInt64Entries();
		AddColorEntries();
		AddIntrinsicArrayEntries();
	}

	private DataConverter()
	{
	}

	public static bool CanConvert(object source, Type targetType)
	{
		if (source == null || (object)targetType == null)
		{
			return false;
		}
		bool result = true;
		Type type = source.GetType();
		if ((object)type != targetType && (!(source is IConvertibleType) || !((IConvertibleType)source).CanConvertTo(targetType)) && !ConversionMap.HasEntry(type, targetType))
		{
			if (!targetType.IsArray)
			{
				goto IL_00ce;
			}
			int arrayRank = targetType.GetArrayRank();
			if (arrayRank == 1)
			{
				if ((type.IsArray || !CanConvertScalarTo1DArray(source, targetType)) && (!type.IsArray || type.GetArrayRank() != 1 || !CanConvert1DArrayTo1DArray(source, targetType)))
				{
					goto IL_00ce;
				}
			}
			else if (arrayRank != 2 || ((type.IsArray || !CanConvertScalarTo2DArray(source, targetType)) && (!type.IsArray || type.GetArrayRank() != 1 || !CanConvert1DArrayTo2DArray(source, targetType)) && (!type.IsArray || type.GetArrayRank() != 2 || !CanConvert2DArrayTo2DArray(source, targetType))))
			{
				goto IL_00ce;
			}
		}
		goto IL_00d0;
		IL_00d0:
		return result;
		IL_00ce:
		result = false;
		goto IL_00d0;
	}

	public static bool CanConvert<TData>(object source)
	{
		return CanConvert(source, typeof(TData));
	}

	public static object Convert(object source, Type targetType)
	{
		if (source == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("source");
		}
		if ((object)targetType == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("targetType");
		}
		Type type = source.GetType();
		if ((object)type == targetType)
		{
			return source;
		}
		if (source is IConvertibleType convertibleType && convertibleType.CanConvertTo(targetType))
		{
			return convertibleType.ConvertTo(targetType);
		}
		if (ConversionMap.HasEntry(type, targetType))
		{
			return ConversionMap[type, targetType](source, targetType);
		}
		if (targetType.IsArray)
		{
			switch (targetType.GetArrayRank())
			{
			case 1:
				if (!type.IsArray && CanConvertScalarTo1DArray(source, targetType))
				{
					return ConvertScalarTo1DArray(source, targetType);
				}
				if (type.IsArray && type.GetArrayRank() == 1 && CanConvert1DArrayTo1DArray(source, targetType))
				{
					return Convert1DArrayTo1DArray(source, targetType);
				}
				break;
			case 2:
				if (!type.IsArray && CanConvertScalarTo2DArray(source, targetType))
				{
					return ConvertScalarTo2DArray(source, targetType);
				}
				if (type.IsArray && type.GetArrayRank() == 1 && CanConvert1DArrayTo2DArray(source, targetType))
				{
					return Convert1DArrayTo2DArray(source, targetType);
				}
				if (type.IsArray && type.GetArrayRank() == 2 && CanConvert2DArrayTo2DArray(source, targetType))
				{
					return Convert2DArrayTo2DArray(source, targetType);
				}
				break;
			}
		}
		throw ExceptionBuilder.InvalidCast(type, targetType);
	}

	public static TData Convert<TData>(object source)
	{
		return (TData)Convert(source, typeof(TData));
	}

	public static TData Convert<TData>(DateTime sourceDateTime)
	{
		if ((object)typeof(TData) == typeof(double))
		{
			return (TData)(object)ConvertFromDateTimeToDouble(sourceDateTime);
		}
		return (TData)Convert(sourceDateTime, typeof(TData));
	}

	public static TData Convert<TData>(TimeSpan sourceTimeSpan)
	{
		if ((object)typeof(TData) == typeof(double))
		{
			return (TData)(object)ConvertFromTimeSpanToDouble(sourceTimeSpan);
		}
		return (TData)Convert(sourceTimeSpan, typeof(TData));
	}

	private static bool CanConvertScalarTo1DArray(object source, Type targetArrayType)
	{
		return CanConvert(source, targetArrayType.GetElementType());
	}

	private static bool CanConvertScalarTo2DArray(object source, Type targetArrayType)
	{
		return CanConvert(source, targetArrayType.GetElementType());
	}

	private static bool CanConvert1DArrayTo1DArray(object source, Type targetArrayType)
	{
		Array array = (Array)source;
		object obj = null;
		for (int i = 0; i < array.Length; i++)
		{
			object value = array.GetValue(i);
			if (value != null)
			{
				obj = value;
				break;
			}
		}
		if (obj != null)
		{
			return CanConvert(obj, targetArrayType.GetElementType());
		}
		return false;
	}

	private static bool CanConvert1DArrayTo2DArray(object source, Type targetArrayType)
	{
		Array array = (Array)source;
		object obj = null;
		for (int i = 0; i < array.Length; i++)
		{
			object value = array.GetValue(i);
			if (value != null)
			{
				obj = value;
				break;
			}
		}
		if (obj != null)
		{
			return CanConvert(obj, targetArrayType.GetElementType());
		}
		return false;
	}

	private static bool CanConvert2DArrayTo2DArray(object source, Type targetArrayType)
	{
		Array array = (Array)source;
		object obj = null;
		int length = array.GetLength(0);
		int length2 = array.GetLength(1);
		for (int i = 0; i < length; i++)
		{
			for (int j = 0; j < length2; j++)
			{
				object value = array.GetValue(new int[2] { i, j });
				if (value != null)
				{
					obj = value;
					break;
				}
			}
			if (obj != null)
			{
				break;
			}
		}
		if (obj != null)
		{
			return CanConvert(obj, targetArrayType.GetElementType());
		}
		return false;
	}

	private static object ConvertScalarTo1DArray(object source, Type targetArrayType)
	{
		Type elementType = targetArrayType.GetElementType();
		Array array = Array.CreateInstance(elementType, 1);
		array.SetValue(Convert(source, elementType), 0);
		return array;
	}

	private static object ConvertScalarTo2DArray(object source, Type targetArrayType)
	{
		Type elementType = targetArrayType.GetElementType();
		Array array = Array.CreateInstance(elementType, new int[2] { 1, 1 });
		object value = Convert(source, elementType);
		int[] indices = new int[2];
		array.SetValue(value, indices);
		return array;
	}

	private static object Convert1DArrayTo1DArray(object source, Type targetArrayType)
	{
		Array array = (Array)source;
		Type elementType = targetArrayType.GetElementType();
		Array array2 = Array.CreateInstance(elementType, array.Length);
		for (int i = 0; i < array.Length; i++)
		{
			array2.SetValue(Convert(array.GetValue(i), elementType), i);
		}
		return array2;
	}

	private static object Convert1DArrayTo2DArray(object source, Type targetArrayType)
	{
		Array array = (Array)source;
		Type elementType = targetArrayType.GetElementType();
		Array array2 = Array.CreateInstance(elementType, new int[2] { 1, array.Length });
		for (int i = 0; i < array.Length; i++)
		{
			array2.SetValue(Convert(array.GetValue(i), elementType), new int[2] { 0, i });
		}
		return array2;
	}

	private static object Convert2DArrayTo2DArray(object source, Type targetArrayType)
	{
		Array array = (Array)source;
		Type elementType = targetArrayType.GetElementType();
		int length = array.GetLength(0);
		int length2 = array.GetLength(1);
		Array array2 = Array.CreateInstance(elementType, new int[2] { length, length2 });
		for (int i = 0; i < length; i++)
		{
			for (int j = 0; j < length2; j++)
			{
				array2.SetValue(Convert(array.GetValue(new int[2] { i, j }), elementType), new int[2] { i, j });
			}
		}
		return array2;
	}

	private static void AddBooleanEntries()
	{
		Type typeFromHandle = typeof(bool);
		ConversionMap.AddEntry(typeFromHandle, typeFromHandle, TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(byte), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(decimal), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(double), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(short), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(int), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(long), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(sbyte), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(string), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(float), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(ushort), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(uint), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(ulong), TypeConversionMap.DefaultHandler);
	}

	private static void AddByteEntries()
	{
		Type typeFromHandle = typeof(byte);
		ConversionMap.AddEntry(typeFromHandle, typeof(bool), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeFromHandle, TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(char), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(decimal), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(double), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(short), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(int), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(long), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(sbyte), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(string), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(float), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(ushort), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(uint), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(ulong), TypeConversionMap.DefaultHandler);
	}

	private static void AddCharEntries()
	{
		Type typeFromHandle = typeof(char);
		ConversionMap.AddEntry(typeFromHandle, typeof(byte), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeFromHandle, TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(short), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(int), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(long), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(sbyte), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(string), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(ushort), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(uint), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(ulong), TypeConversionMap.DefaultHandler);
	}

	private static void AddDateTimeEntries()
	{
		Type typeFromHandle = typeof(DateTime);
		ConversionMap.AddEntry(typeFromHandle, typeFromHandle, TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(string), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(double), FromDateTimeHandler);
		ConversionMap.AddEntry(typeof(DateTime[]), typeof(double[]), FromDateTimeArrayHandler);
	}

	private static void AddDecimalEntries()
	{
		Type typeFromHandle = typeof(decimal);
		ConversionMap.AddEntry(typeFromHandle, typeof(bool), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(byte), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeFromHandle, TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(double), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(short), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(int), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(long), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(sbyte), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(string), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(float), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(ushort), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(uint), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(ulong), TypeConversionMap.DefaultHandler);
	}

	private static void AddDoubleEntries()
	{
		Type typeFromHandle = typeof(double);
		ConversionMap.AddEntry(typeFromHandle, typeof(bool), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(byte), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(decimal), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeFromHandle, TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(short), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(int), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(long), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(sbyte), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(string), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(float), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(ushort), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(uint), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(ulong), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(ComplexDouble), ToComplexDoubleHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(DateTime), ToDateTimeHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(TimeSpan), ToTimeSpanHandler);
	}

	private static void AddInt16Entries()
	{
		Type typeFromHandle = typeof(short);
		ConversionMap.AddEntry(typeFromHandle, typeof(bool), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(byte), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(char), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(decimal), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(double), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeFromHandle, TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(int), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(long), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(sbyte), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(string), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(float), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(ushort), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(uint), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(ulong), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(ComplexInt16), ToComplexInt16Handler);
		ConversionMap.AddEntry(typeof(ComplexInt16), typeof(ComplexDouble), ToComplexDoubleHandler);
	}

	private static void AddInt32Entries()
	{
		Type typeFromHandle = typeof(int);
		ConversionMap.AddEntry(typeFromHandle, typeof(bool), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(byte), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(char), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(decimal), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(double), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(short), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeFromHandle, TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(long), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(sbyte), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(string), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(float), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(ushort), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(uint), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(ulong), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(Color), ToColorHandler);
	}

	private static void AddInt64Entries()
	{
		Type typeFromHandle = typeof(long);
		ConversionMap.AddEntry(typeFromHandle, typeof(bool), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(byte), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(char), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(decimal), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(double), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(short), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(int), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeFromHandle, TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(sbyte), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(string), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(float), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(ushort), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(uint), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(ulong), TypeConversionMap.DefaultHandler);
	}

	private static void AddSByteEntries()
	{
		Type typeFromHandle = typeof(sbyte);
		ConversionMap.AddEntry(typeFromHandle, typeof(bool), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(byte), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(char), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(decimal), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(double), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(short), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(int), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(long), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeFromHandle, TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(string), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(float), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(ushort), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(uint), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(ulong), TypeConversionMap.DefaultHandler);
	}

	private static void AddSingleEntries()
	{
		Type typeFromHandle = typeof(float);
		ConversionMap.AddEntry(typeFromHandle, typeof(bool), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(byte), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(decimal), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(double), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(short), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(int), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(long), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(sbyte), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(string), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeFromHandle, TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(ushort), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(uint), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(ulong), TypeConversionMap.DefaultHandler);
	}

	private static void AddStringEntries()
	{
		Type typeFromHandle = typeof(string);
		ConversionMap.AddEntry(typeFromHandle, typeof(bool), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(byte), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(char), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(DateTime), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(decimal), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(double), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(short), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(int), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(long), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(sbyte), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeFromHandle, TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(float), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(ushort), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(uint), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(ulong), TypeConversionMap.DefaultHandler);
	}

	private static void AddTimeSpanEntries()
	{
		Type typeFromHandle = typeof(TimeSpan);
		ConversionMap.AddEntry(typeFromHandle, typeof(double), FromTimeSpanHandler);
		ConversionMap.AddEntry(typeof(TimeSpan[]), typeof(double[]), FromTimeSpanArrayHandler);
	}

	private static void AddUInt16Entries()
	{
		Type typeFromHandle = typeof(ushort);
		ConversionMap.AddEntry(typeFromHandle, typeof(bool), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(byte), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(char), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(decimal), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(double), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(short), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(int), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(long), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(sbyte), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(string), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(float), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeFromHandle, TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(uint), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(ulong), TypeConversionMap.DefaultHandler);
	}

	private static void AddUInt32Entries()
	{
		Type typeFromHandle = typeof(uint);
		ConversionMap.AddEntry(typeFromHandle, typeof(bool), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(byte), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(char), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(decimal), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(double), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(short), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(int), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(long), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(sbyte), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(string), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(float), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(ushort), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeFromHandle, TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(ulong), TypeConversionMap.DefaultHandler);
	}

	private static void AddUInt64Entries()
	{
		Type typeFromHandle = typeof(ulong);
		ConversionMap.AddEntry(typeFromHandle, typeof(bool), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(byte), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(char), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(decimal), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(double), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(short), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(int), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(long), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(sbyte), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(string), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(float), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(ushort), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(uint), TypeConversionMap.DefaultHandler);
		ConversionMap.AddEntry(typeFromHandle, typeFromHandle, TypeConversionMap.DefaultHandler);
	}

	private static void AddColorEntries()
	{
		Type typeFromHandle = typeof(Color);
		ConversionMap.AddEntry(typeFromHandle, typeFromHandle, FromColorHandler);
		ConversionMap.AddEntry(typeFromHandle, typeof(int), FromColorHandler);
	}

	private static void AddIntrinsicArrayEntries()
	{
		Type typeFromHandle = typeof(double[]);
		ConversionMap.AddEntry(typeof(byte[]), typeFromHandle, ToDoubleArrayHandler);
		ConversionMap.AddEntry(typeof(sbyte[]), typeFromHandle, ToDoubleArrayHandler);
		ConversionMap.AddEntry(typeof(short[]), typeFromHandle, ToDoubleArrayHandler);
		ConversionMap.AddEntry(typeof(ushort[]), typeFromHandle, ToDoubleArrayHandler);
		ConversionMap.AddEntry(typeof(int[]), typeFromHandle, ToDoubleArrayHandler);
		ConversionMap.AddEntry(typeof(uint[]), typeFromHandle, ToDoubleArrayHandler);
		ConversionMap.AddEntry(typeof(float[]), typeFromHandle, ToDoubleArrayHandler);
		ConversionMap.AddEntry(typeof(long[]), typeFromHandle, ToDoubleArrayHandler);
		ConversionMap.AddEntry(typeof(ulong[]), typeFromHandle, ToDoubleArrayHandler);
	}

	private static void AddGenericAnalogWaveformEntries()
	{
		ConversionMap.AddEntry(typeof(sbyte[]), typeof(AnalogWaveform<sbyte>), ToGenericAnalogWaveformHandler);
		ConversionMap.AddEntry(typeof(short[]), typeof(AnalogWaveform<short>), ToGenericAnalogWaveformHandler);
		ConversionMap.AddEntry(typeof(int[]), typeof(AnalogWaveform<int>), ToGenericAnalogWaveformHandler);
		ConversionMap.AddEntry(typeof(long[]), typeof(AnalogWaveform<long>), ToGenericAnalogWaveformHandler);
		ConversionMap.AddEntry(typeof(byte[]), typeof(AnalogWaveform<byte>), ToGenericAnalogWaveformHandler);
		ConversionMap.AddEntry(typeof(ushort[]), typeof(AnalogWaveform<ushort>), ToGenericAnalogWaveformHandler);
		ConversionMap.AddEntry(typeof(uint[]), typeof(AnalogWaveform<uint>), ToGenericAnalogWaveformHandler);
		ConversionMap.AddEntry(typeof(ulong[]), typeof(AnalogWaveform<ulong>), ToGenericAnalogWaveformHandler);
		ConversionMap.AddEntry(typeof(float[]), typeof(AnalogWaveform<float>), ToGenericAnalogWaveformHandler);
		ConversionMap.AddEntry(typeof(double[]), typeof(AnalogWaveform<double>), ToGenericAnalogWaveformHandler);
		ConversionMap.AddEntry(typeof(decimal[]), typeof(AnalogWaveform<decimal>), ToGenericAnalogWaveformHandler);
		ConversionMap.AddEntry(typeof(sbyte[,]), typeof(AnalogWaveform<sbyte>[]), ToGenericAnalogWaveformArrayHandler);
		ConversionMap.AddEntry(typeof(short[,]), typeof(AnalogWaveform<short>[]), ToGenericAnalogWaveformArrayHandler);
		ConversionMap.AddEntry(typeof(int[,]), typeof(AnalogWaveform<int>[]), ToGenericAnalogWaveformArrayHandler);
		ConversionMap.AddEntry(typeof(long[,]), typeof(AnalogWaveform<long>[]), ToGenericAnalogWaveformArrayHandler);
		ConversionMap.AddEntry(typeof(byte[,]), typeof(AnalogWaveform<byte>[]), ToGenericAnalogWaveformArrayHandler);
		ConversionMap.AddEntry(typeof(ushort[,]), typeof(AnalogWaveform<ushort>[]), ToGenericAnalogWaveformArrayHandler);
		ConversionMap.AddEntry(typeof(uint[,]), typeof(AnalogWaveform<uint>[]), ToGenericAnalogWaveformArrayHandler);
		ConversionMap.AddEntry(typeof(ulong[,]), typeof(AnalogWaveform<ulong>[]), ToGenericAnalogWaveformArrayHandler);
		ConversionMap.AddEntry(typeof(float[,]), typeof(AnalogWaveform<float>[]), ToGenericAnalogWaveformArrayHandler);
		ConversionMap.AddEntry(typeof(double[,]), typeof(AnalogWaveform<double>[]), ToGenericAnalogWaveformArrayHandler);
		ConversionMap.AddEntry(typeof(decimal[,]), typeof(AnalogWaveform<decimal>[]), ToGenericAnalogWaveformArrayHandler);
	}

	private static object ConvertToComplexDoubleHandler(object source, Type targetType)
	{
		if (typeof(double).IsInstanceOfType(source))
		{
			double real = (double)source;
			return ComplexDouble.FromDouble(real);
		}
		if (typeof(ComplexInt16).IsInstanceOfType(source))
		{
			ComplexInt16 complexInt = (ComplexInt16)source;
			return new ComplexDouble(complexInt.Real, complexInt.Imaginary);
		}
		throw ExceptionBuilder.InvalidCast(source.GetType(), targetType);
	}

	private static object ConvertToComplexInt16Handler(object source, Type targetType)
	{
		if (!typeof(short).IsInstanceOfType(source))
		{
			throw ExceptionBuilder.InvalidCast(source.GetType(), targetType);
		}
		short real = (short)source;
		return ComplexInt16.FromInt16(real);
	}

	private static object ConvertFromDateTimeHandler(object source, Type targetType)
	{
		if ((object)targetType != typeof(double))
		{
			throw ExceptionBuilder.InvalidCast(source.GetType(), targetType);
		}
		DateTime sourceDateTime = (DateTime)source;
		return ConvertFromDateTimeToDouble(sourceDateTime);
	}

	private static double ConvertFromDateTimeToDouble(DateTime sourceDateTime)
	{
		return (double)((decimal)sourceDateTime.Ticks / 10000000m);
	}

	private static object ConvertFromDateTimeArrayHandler(object source, Type targetType)
	{
		if ((object)targetType != typeof(double[]))
		{
			throw ExceptionBuilder.InvalidCast(source.GetType(), targetType);
		}
		DateTime[] array = (DateTime[])source;
		double[] array2 = new double[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = ConvertFromDateTimeToDouble(array[i]);
		}
		return array2;
	}

	private static object ConvertToDateTimeHandler(object source, Type targetType)
	{
		object obj = null;
		if (typeof(double).IsInstanceOfType(source))
		{
			double num = (double)source;
			if (num < 0.0 || num > MaxDoubleDateTimeValue)
			{
				throw ExceptionBuilder.CannotConvertDoubleToDateTime("source");
			}
			return new DateTime((long)((decimal)num * 10000000m));
		}
		throw ExceptionBuilder.InvalidCast(source.GetType(), targetType);
	}

	private static object ConvertFromTimeSpanHandler(object source, Type targetType)
	{
		if ((object)targetType != typeof(double))
		{
			throw ExceptionBuilder.InvalidCast(source.GetType(), targetType);
		}
		TimeSpan sourceTimeSpan = (TimeSpan)source;
		return ConvertFromTimeSpanToDouble(sourceTimeSpan);
	}

	private static double ConvertFromTimeSpanToDouble(TimeSpan sourceTimeSpan)
	{
		return (double)sourceTimeSpan.Ticks / 10000000.0;
	}

	private static object ConvertFromTimeSpanArrayHandler(object source, Type targetType)
	{
		if ((object)targetType != typeof(double[]))
		{
			throw ExceptionBuilder.InvalidCast(source.GetType(), targetType);
		}
		TimeSpan[] array = (TimeSpan[])source;
		double[] array2 = new double[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = ConvertFromTimeSpanToDouble(array[i]);
		}
		return array2;
	}

	private static object ConvertToTimeSpanHandler(object source, Type targetType)
	{
		object obj = null;
		if (typeof(double).IsInstanceOfType(source))
		{
			double num = (double)source;
			return new TimeSpan((long)(num * 10000000.0));
		}
		throw ExceptionBuilder.InvalidCast(source.GetType(), targetType);
	}

	private static object ConvertFromColorHandler(object source, Type targetType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		_ = (Color)source;
		if ((object)targetType == typeof(Color))
		{
			return source;
		}
		throw ExceptionBuilder.InvalidCast(source.GetType(), targetType);
	}

	private static object ConvertToColorHandler(object source, Type targetType)
	{
		Type type = source.GetType();
		if ((object)type == typeof(Color))
		{
			return source;
		}
		throw ExceptionBuilder.InvalidCast(type, targetType);
	}

	private static object ConvertToGenericAnalogWaveformHandler(object source, Type targetType)
	{
		Type type = source.GetType();
		object obj = null;
		if ((object)type == typeof(sbyte[]))
		{
			return AnalogWaveform<sbyte>.FromArray1D((sbyte[])source);
		}
		if ((object)type == typeof(short[]))
		{
			return AnalogWaveform<short>.FromArray1D((short[])source);
		}
		if ((object)type == typeof(int[]))
		{
			return AnalogWaveform<int>.FromArray1D((int[])source);
		}
		if ((object)type == typeof(long[]))
		{
			return AnalogWaveform<long>.FromArray1D((long[])source);
		}
		if ((object)type == typeof(byte[]))
		{
			return AnalogWaveform<byte>.FromArray1D((byte[])source);
		}
		if ((object)type == typeof(ushort[]))
		{
			return AnalogWaveform<ushort>.FromArray1D((ushort[])source);
		}
		if ((object)type == typeof(uint[]))
		{
			return AnalogWaveform<uint>.FromArray1D((uint[])source);
		}
		if ((object)type == typeof(ulong[]))
		{
			return AnalogWaveform<ulong>.FromArray1D((ulong[])source);
		}
		if ((object)type == typeof(float[]))
		{
			return AnalogWaveform<float>.FromArray1D((float[])source);
		}
		if ((object)type == typeof(double[]))
		{
			return AnalogWaveform<double>.FromArray1D((double[])source);
		}
		if ((object)type == typeof(decimal[]))
		{
			return AnalogWaveform<decimal>.FromArray1D((decimal[])source);
		}
		throw ExceptionBuilder.InvalidCast(type, targetType);
	}

	private static object ConvertToGenericAnalogWaveformArrayHandler(object source, Type targetType)
	{
		Type type = source.GetType();
		object obj = null;
		if ((object)type == typeof(sbyte[,]))
		{
			return AnalogWaveform<sbyte>.FromArray2D((sbyte[,])source);
		}
		if ((object)type == typeof(short[,]))
		{
			return AnalogWaveform<short>.FromArray2D((short[,])source);
		}
		if ((object)type == typeof(int[,]))
		{
			return AnalogWaveform<int>.FromArray2D((int[,])source);
		}
		if ((object)type == typeof(long[,]))
		{
			return AnalogWaveform<long>.FromArray2D((long[,])source);
		}
		if ((object)type == typeof(byte[,]))
		{
			return AnalogWaveform<byte>.FromArray2D((byte[,])source);
		}
		if ((object)type == typeof(ushort[,]))
		{
			return AnalogWaveform<ushort>.FromArray2D((ushort[,])source);
		}
		if ((object)type == typeof(uint[,]))
		{
			return AnalogWaveform<uint>.FromArray2D((uint[,])source);
		}
		if ((object)type == typeof(ulong[,]))
		{
			return AnalogWaveform<ulong>.FromArray2D((ulong[,])source);
		}
		if ((object)type == typeof(float[,]))
		{
			return AnalogWaveform<float>.FromArray2D((float[,])source);
		}
		if ((object)type == typeof(double[,]))
		{
			return AnalogWaveform<double>.FromArray2D((double[,])source);
		}
		if ((object)type == typeof(decimal[,]))
		{
			return AnalogWaveform<decimal>.FromArray2D((decimal[,])source);
		}
		throw ExceptionBuilder.InvalidCast(type, targetType);
	}

	private static object ConvertToDoubleArrayHandler(object source, Type targetType)
	{
		Array array = source as Array;
		int length = array.GetLength(0);
		double[] array2 = new double[length];
		Array.Copy(array, array2, length);
		return array2;
	}
}
