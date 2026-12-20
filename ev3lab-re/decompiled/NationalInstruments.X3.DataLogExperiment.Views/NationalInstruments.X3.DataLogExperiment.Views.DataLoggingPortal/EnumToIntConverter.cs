using System;
using System.Globalization;
using System.Windows.Data;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public class EnumToIntConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return (int)value;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Enum.Parse(targetType, value.ToString(), ignoreCase: true);
	}
}
