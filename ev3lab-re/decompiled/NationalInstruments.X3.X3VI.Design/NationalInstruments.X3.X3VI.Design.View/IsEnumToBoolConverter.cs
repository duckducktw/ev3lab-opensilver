using System;
using System.Globalization;
using System.Windows.Data;

namespace NationalInstruments.X3.X3VI.Design.View;

[ValueConversion(typeof(Enum), typeof(bool))]
public class IsEnumToBoolConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo cultureInfo)
	{
		if (value == null || parameter == null)
		{
			return false;
		}
		return value.ToString().Equals(parameter.ToString(), StringComparison.InvariantCultureIgnoreCase);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo cultureInfo)
	{
		if (value == null || parameter == null)
		{
			return false;
		}
		if ((bool)value)
		{
			return Enum.Parse(targetType, parameter.ToString(), ignoreCase: true);
		}
		return null;
	}
}
