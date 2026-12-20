using System;
using System.Globalization;
using System.Windows.Data;

namespace NationalInstruments.Core.ValueConverters;

public class BooleanToNotBooleanConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if ((object)targetType != typeof(bool))
		{
			return true;
		}
		if (value != null)
		{
			return !(bool)value;
		}
		return true;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Convert(value, targetType, parameter, culture);
	}
}
