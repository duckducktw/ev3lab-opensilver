using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using NationalInstruments.X3.X3VI.Design.ViewModel.Block;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;

public class WiredImageVisibilityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string configuredValue = value as string;
		return (object)(!BlockTerminalViewModel.ConfiguredValueIndicatesWireable(configuredValue) ? Visibility.Collapsed : Visibility.Visible);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
