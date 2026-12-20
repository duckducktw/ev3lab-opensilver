using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace NationalInstruments.Shell;

public class BooleanToVisibilityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		bool? flag = value as bool?;
		if (flag.HasValue)
		{
			if (flag.Value)
			{
				return (object)(Visibility)0;
			}
			return (object)(Visibility)1;
		}
		return (object)(Visibility)0;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return false;
	}
}
