using System;
using System.Globalization;
using System.Windows.Data;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.X3VI.Design.View.Wireless;

public class WirelessStateToStringConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value != null && value is WirelessState)
		{
			switch ((WirelessState)value)
			{
			case WirelessState.Unavailable:
				return GeneralDialogs.WirelessStateUnavailable;
			case WirelessState.Available:
				return GeneralDialogs.WirelessStateAvailable;
			case WirelessState.Connected:
				return GeneralDialogs.WirelessStateConnected;
			}
		}
		return string.Empty;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
