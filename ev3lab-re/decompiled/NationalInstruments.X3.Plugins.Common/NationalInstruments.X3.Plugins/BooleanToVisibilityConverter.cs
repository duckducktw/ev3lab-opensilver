using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace NationalInstruments.X3.Plugins;

public sealed class BooleanToVisibilityConverter : IValueConverter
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
		return (object)(flag ? Visibility.Visible : Visibility.Collapsed);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		return value is Visibility && (int)(Visibility)value == 0;
	}
}
