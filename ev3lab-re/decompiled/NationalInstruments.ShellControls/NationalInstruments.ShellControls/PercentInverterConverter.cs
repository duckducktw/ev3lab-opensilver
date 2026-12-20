using System;
using System.Globalization;
using System.Windows.Data;

namespace NationalInstruments.ShellControls;

public class PercentInverterConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		double num = (double)value;
		return 1.0 - num;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		double num = (double)value;
		return 1.0 - num;
	}
}
