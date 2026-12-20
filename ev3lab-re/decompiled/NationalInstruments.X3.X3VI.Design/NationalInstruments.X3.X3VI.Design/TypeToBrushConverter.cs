using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.X3.X3VI.Design;

public class TypeToBrushConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		if (!(value is IDataType dataType))
		{
			return Brushes.Black;
		}
		if (dataType == X3SequenceWireDataType.DataType)
		{
			Color color = GetColor(178, 178, 178);
			return (object)new SolidColorBrush(color);
		}
		return Convert(dataType);
	}

	private object Convert(IDataType dataType)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected Obj, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected Obj, but got Unknown
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected Obj, but got Unknown
		if (dataType == BuiltinDataType.Void)
		{
			return Brushes.Black;
		}
		switch (dataType.TypeCode)
		{
		case TypeCode.Object:
			if (dataType.IsArray)
			{
				return Convert(dataType.GetElementType());
			}
			return Brushes.Black;
		case TypeCode.Empty:
		case TypeCode.DBNull:
		case TypeCode.Char:
		case TypeCode.DateTime:
			return Brushes.Black;
		case TypeCode.Boolean:
		{
			Color color = GetColor(152, 208, 192);
			return (object)new SolidColorBrush(color);
		}
		case TypeCode.SByte:
		case TypeCode.Byte:
		case TypeCode.Int16:
		case TypeCode.UInt16:
		case TypeCode.Int32:
		case TypeCode.UInt32:
		case TypeCode.Int64:
		case TypeCode.UInt64:
		case TypeCode.Single:
		case TypeCode.Double:
		case TypeCode.Decimal:
		{
			Color color = GetColor(248, 232, 152);
			return (object)new SolidColorBrush(color);
		}
		case TypeCode.String:
		{
			Color color = GetColor(248, 152, 104);
			return (object)new SolidColorBrush(color);
		}
		default:
			return Brushes.Black;
		}
	}

	private Color GetColor(byte red, byte green, byte blue)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Color result = default;
		result.A = byte.MaxValue;
		result.R = red;
		result.G = green;
		result.B = blue;
		return result;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
