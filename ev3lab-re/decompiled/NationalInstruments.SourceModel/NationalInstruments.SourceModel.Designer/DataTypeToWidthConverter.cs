using System;
using System.Globalization;
using System.Windows.Data;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.SourceModel.Designer;

[ValueConversion(typeof(object), typeof(double))]
public class DataTypeToWidthConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		IDataType dataType = DataTypeConverterHelpers.ConvertObjectToIDataType(value);
		if (value == null || dataType == null)
		{
			return 1.0;
		}
		return ConvertType(dataType);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	public static double ConvertType(IDataType type)
	{
		if (type == BuiltinDataType.Void)
		{
			return 1.0;
		}
		if (type.IsArray)
		{
			return ConvertType(type.GetElementType()) + (double)Math.Min(type.GetArrayRank(), 4);
		}
		if (type.IsValueType && !type.IsPrimitive)
		{
			return 3.0;
		}
		return 1.0;
	}
}
