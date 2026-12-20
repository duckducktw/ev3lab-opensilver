using System;
using System.Globalization;
using System.Windows.Data;

namespace Microsoft.Silverlight.Testing.Client;

public sealed class InvertValueConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value != null)
		{
			bool flag = (bool)value;
			return !flag;
		}
		return false;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return null;
	}
}
