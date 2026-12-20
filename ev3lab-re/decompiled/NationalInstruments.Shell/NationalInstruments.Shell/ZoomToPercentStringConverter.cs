using System;
using System.Globalization;
using System.Windows.Data;

namespace NationalInstruments.Shell;

public class ZoomToPercentStringConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value != null)
		{
			double num = (double)value;
			num *= 100.0;
			return ((int)num).ToString(new NumberFormatInfo()) + "%";
		}
		return "100%";
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return null;
	}
}
