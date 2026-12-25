using System;
using System.Globalization;
using System.Windows.Data;

namespace NationalInstruments.X3.Plugins.ImageEditor;

public class TextStyleConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string format = (string)value;
		int num = int.Parse((string)parameter);
		return string.Format(format, num);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
