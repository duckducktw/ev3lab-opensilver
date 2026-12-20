using System;
using System.Globalization;
using System.Windows.Data;

namespace NationalInstruments.Shell;

public class ZoomToPercentDoubleConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value != null)
		{
			double num = (double)value;
			if (num > 1.0)
			{
				num--;
			}
			else
			{
				num = ((!(num < 1.0)) ? 0.0 : ((1.0 - num) * -10.0));
			}
			return num;
		}
		return 0.0;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value != null)
		{
			double num = (double)value;
			if (num > 0.0)
			{
				num++;
			}
			else
			{
				num = ((!(num < 0.0)) ? 1.0 : (1.0 - num / -10.0));
			}
			if (num > 10.0)
			{
				num = 10.0;
			}
			if (num < 0.1)
			{
				num = 0.1;
			}
			return num;
		}
		return 1.0;
	}
}
