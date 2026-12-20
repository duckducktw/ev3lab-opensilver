using System;
using System.Globalization;
using System.Windows.Data;

namespace NationalInstruments.X3.ActivityEditor.Design.View;

public class IndexToStringConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is int)
		{
			return ((int)value + 1).ToString();
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is string && int.TryParse((string)value, out var result))
		{
			return result - 1;
		}
		return -1;
	}
}
