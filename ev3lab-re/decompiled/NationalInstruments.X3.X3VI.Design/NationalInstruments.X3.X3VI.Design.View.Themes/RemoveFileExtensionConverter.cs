using System;
using System.Globalization;
using System.Windows.Data;

namespace NationalInstruments.X3.X3VI.Design.View.Themes;

public class RemoveFileExtensionConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is string)
		{
			string text = (string)value;
			text = (text.EndsWith(" *") ? text.Substring(0, text.Length - 2) : text);
			if (text.EndsWith(".ev3p", StringComparison.OrdinalIgnoreCase))
			{
				text = text.Substring(0, text.Length - ".ev3p".Length);
			}
			else if (text.EndsWith(".ev3e", StringComparison.OrdinalIgnoreCase))
			{
				text = text.Substring(0, text.Length - ".ev3e".Length);
			}
			return text;
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
