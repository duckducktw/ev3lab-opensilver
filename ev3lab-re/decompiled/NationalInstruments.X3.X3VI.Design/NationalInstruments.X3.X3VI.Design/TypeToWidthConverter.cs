using System;
using System.Globalization;
using System.Windows.Data;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Designer;

namespace NationalInstruments.X3.X3VI.Design;

public class TypeToWidthConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		IDataType dataType = DataTypeConverterHelpers.ConvertObjectToIDataType(value);
		if (dataType == null)
		{
			return 4.0;
		}
		if (dataType.IsArray)
		{
			return 8.0;
		}
		return 4.0;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
