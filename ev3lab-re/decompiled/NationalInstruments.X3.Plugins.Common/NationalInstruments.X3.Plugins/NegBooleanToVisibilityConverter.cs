using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace NationalInstruments.X3.Plugins;

public sealed class NegBooleanToVisibilityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		bool flag = false;
		if (value is bool)
		{
			flag = (bool)value;
		}
		else if (value is bool flag2)
		{
			flag = flag2;
		}
		return (object)(flag ? Visibility.Collapsed : Visibility.Visible);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
