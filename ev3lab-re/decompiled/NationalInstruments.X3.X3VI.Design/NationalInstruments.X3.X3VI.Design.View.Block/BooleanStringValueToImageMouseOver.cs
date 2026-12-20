using System;
using System.Globalization;
using System.Windows.Data;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public class BooleanStringValueToImageMouseOver : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is string text)
		{
			string text2 = text.ToUpperInvariant();
			if (text2 == "TRUE")
			{
				return "Resources/check-true-white.png";
			}
			if (text2 == "FALSE")
			{
				return "Resources/cross-false-white.png";
			}
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
