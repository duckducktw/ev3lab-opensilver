using System;
using System.Globalization;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public static class LiteralTypeConversionHelpers
{
	public static object ConvertToType(object data, IDataType currentType, IDataType requestedType, CultureInfo cultureInfo)
	{
		try
		{
			if (currentType.IsArray && requestedType.IsArray)
			{
				if (currentType.GetArrayRank() == requestedType.GetArrayRank())
				{
					return HandleArrayToArray((Array)data, currentType.GetElementType(), requestedType.GetElementType(), cultureInfo);
				}
				return null;
			}
			if (!currentType.IsArray && !requestedType.IsArray)
			{
				return HandleSingleToSingle(data, currentType, requestedType, cultureInfo);
			}
			return HandleUnknownConvert(data, requestedType);
		}
		catch (ArgumentException)
		{
			return null;
		}
	}

	private static object HandleUnknownConvert(object data, IDataType requestedType)
	{
		return DataServices.ConvertData(data, requestedType);
	}

	private static object HandleSingleToSingle(object data, IDataType currentType, IDataType requestedType, CultureInfo cultureInfo)
	{
		if (currentType.IsNumeric() && requestedType.IsNumeric())
		{
			return LiteralDataConverter.Coerse(data, currentType, requestedType, cultureInfo);
		}
		return null;
	}

	private static object HandleArrayToArray(Array data, IDataType currentType, IDataType requestedType, CultureInfo cultureInfo)
	{
		if (currentType.IsNumeric() && requestedType.IsNumeric())
		{
			Array array = Array.CreateInstance(requestedType.CompiledType, data.Length);
			for (int i = 0; i < data.Length; i++)
			{
				array.SetValue(LiteralDataConverter.Coerse(data.GetValue(i), currentType, requestedType, cultureInfo), i);
			}
			return array;
		}
		return null;
	}
}
