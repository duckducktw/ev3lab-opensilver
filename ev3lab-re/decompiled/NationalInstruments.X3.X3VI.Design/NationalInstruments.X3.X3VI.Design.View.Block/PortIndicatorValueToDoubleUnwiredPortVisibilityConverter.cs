using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using NationalInstruments.X3.X3VI.Design.ViewModel.Block;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public class PortIndicatorValueToDoubleUnwiredPortVisibilityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string text = value as string;
		if (BlockTerminalViewModel.ConfiguredValueIndicatesWireable(text))
		{
			return (object)(Visibility)1;
		}
		if (text == null || !Enumerable.Contains(text, '+'))
		{
			return (object)(Visibility)1;
		}
		return (object)(Visibility)0;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
