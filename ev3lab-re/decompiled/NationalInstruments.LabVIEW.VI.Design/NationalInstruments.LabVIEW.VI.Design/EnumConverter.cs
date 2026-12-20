using System;
using System.Globalization;
using System.Windows.Data;

namespace NationalInstruments.LabVIEW.VI.Design;

public class EnumConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (targetType.IsAssignableFrom(typeof(bool)) && targetType.IsAssignableFrom(typeof(string)))
		{
			throw new ArgumentException("EnumConverter can only convert to boolean or string.");
		}
		if ((object)targetType == typeof(string))
		{
			return value.ToString();
		}
		return string.Compare(value.ToString(), (string)parameter, StringComparison.OrdinalIgnoreCase) == 0;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (targetType.IsAssignableFrom(typeof(bool)) && targetType.IsAssignableFrom(typeof(string)))
		{
			throw new ArgumentException("EnumConverter can only convert back value from a string or a boolean.");
		}
		if (!targetType.IsEnum)
		{
			throw new ArgumentException("EnumConverter can only convert value to an Enum Type.");
		}
		if ((object)value.GetType() == typeof(string))
		{
			return Enum.Parse(targetType, (string)value, ignoreCase: true);
		}
		if ((bool)value)
		{
			return Enum.Parse(targetType, (string)parameter, ignoreCase: true);
		}
		return null;
	}
}
