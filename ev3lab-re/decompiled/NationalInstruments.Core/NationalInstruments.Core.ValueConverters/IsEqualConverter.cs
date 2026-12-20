using System;
using System.Globalization;
using System.Windows.Data;

namespace NationalInstruments.Core.ValueConverters;

[ValueConversion(typeof(object), typeof(bool))]
public class IsEqualConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return object.Equals(value, parameter);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if ((bool)value)
		{
			return parameter;
		}
		throw new InvalidOperationException("IsEqualConverter can only invert true, not false.");
	}
}
