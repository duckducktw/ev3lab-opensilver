using System;
using System.Globalization;
using System.Windows.Data;

namespace NationalInstruments.Controls.Converters;

public class PercentToRemainingPercentConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		double? num = value as double?;
		if (num.HasValue)
		{
			return 1.0 - num.Value;
		}
		return 0.0;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Convert(value, targetType, parameter, culture);
	}
}
