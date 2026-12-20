using System;
using System.Globalization;
using System.Windows.Data;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public class VisibleToHeightConverter : IValueConverter
{
	public const double VisibleHeight = 25.0;

	public const double NotVisibleHeight = 23.0;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if ((bool)value)
		{
			return 25.0;
		}
		return 23.0;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
