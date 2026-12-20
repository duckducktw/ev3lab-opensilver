using System;
using System.Globalization;
using System.Windows.Data;

namespace NationalInstruments.PropertyEditing.Design;

public class ValueToStringDisplayConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return string.Empty;
		}
		return value.ToString();
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value != null)
		{
			return value.ToString();
		}
		return value;
	}
}
