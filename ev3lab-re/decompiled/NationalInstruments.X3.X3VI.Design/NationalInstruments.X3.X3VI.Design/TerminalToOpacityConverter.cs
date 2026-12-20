using System;
using System.Globalization;
using System.Windows.Data;

namespace NationalInstruments.X3.X3VI.Design;

public class TerminalToOpacityConverter : IValueConverter
{
	private const double TerminalAdornersOpacity = 0.0;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return 0.0;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
