using System;
using System.Globalization;
using System.Windows.Data;

namespace NationalInstruments.X3.X3VI.Design.View;

[ValueConversion(typeof(DateTime), typeof(string))]
public class DateTimeToStringConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo cultureInfo)
	{
		if (value == null || ((DateTime)value).Ticks == 0)
		{
			return string.Empty;
		}
		return ((DateTime)value).ToString("G", cultureInfo);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
