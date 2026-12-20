using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.SourceModel.Designer;

[ValueConversion(typeof(object), typeof(Brush))]
public class TypeToBrushConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		IDataType dataType = DataTypeConverterHelpers.ConvertObjectToIDataType(value);
		if (value == null || dataType == null)
		{
			return Brushes.Black;
		}
		return ConvertType(dataType);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	public static Brush ConvertType(IDataType type)
	{
		if (type == BuiltinDataType.Void)
		{
			return (Brush)(object)Brushes.Black;
		}
		switch (type.TypeCode)
		{
		case TypeCode.Boolean:
			return (Brush)(object)Brushes.Green;
		case TypeCode.Empty:
		case TypeCode.DBNull:
		case TypeCode.Char:
		case TypeCode.DateTime:
			return (Brush)(object)Brushes.Black;
		case TypeCode.Object:
			if (type.IsEnum)
			{
				return (Brush)(object)Brushes.Blue;
			}
			if (type.IsArray)
			{
				return ConvertType(type.GetElementType());
			}
			if (type.IsValueType)
			{
				return (Brush)(object)Brushes.SaddleBrown;
			}
			return (Brush)(object)Brushes.DarkCyan;
		case TypeCode.Single:
		case TypeCode.Double:
			return (Brush)(object)Brushes.Orange;
		case TypeCode.String:
			return (Brush)(object)Brushes.Magenta;
		case TypeCode.SByte:
		case TypeCode.Byte:
		case TypeCode.Int16:
		case TypeCode.UInt16:
		case TypeCode.Int32:
		case TypeCode.UInt32:
		case TypeCode.Int64:
		case TypeCode.UInt64:
		case TypeCode.Decimal:
			return (Brush)(object)Brushes.Blue;
		default:
			return (Brush)(object)Brushes.Black;
		}
	}
}
