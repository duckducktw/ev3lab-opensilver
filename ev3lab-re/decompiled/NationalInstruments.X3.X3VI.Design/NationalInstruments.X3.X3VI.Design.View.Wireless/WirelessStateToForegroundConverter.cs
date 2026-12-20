using System;
using System.Globalization;
using System.Windows.Data;

namespace NationalInstruments.X3.X3VI.Design.View.Wireless;

public class WirelessStateToForegroundConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value != null && value is WirelessState)
		{
			switch ((WirelessState)value)
			{
			case WirelessState.Unavailable:
				return "#959595";
			}
		}
		return "#141414";
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
