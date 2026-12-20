using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace NationalInstruments.Core.ValueConverters;

[ValueConversion(typeof(object), typeof(Visibility))]
public class VisibleIfNotNullOrEmptyStringConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return (object)(Visibility)1;
		}
		if (string.IsNullOrEmpty(value as string))
		{
			return (object)(Visibility)1;
		}
		return (object)(Visibility)0;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
