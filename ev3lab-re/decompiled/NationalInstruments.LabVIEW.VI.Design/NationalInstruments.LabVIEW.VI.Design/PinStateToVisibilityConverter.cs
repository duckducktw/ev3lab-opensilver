using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace NationalInstruments.LabVIEW.VI.Design;

public class PinStateToVisibilityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if ((PinnedState)value == PinnedState.Collapsed)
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
