using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using NationalInstruments.Controls.Data;

namespace NationalInstruments.Controls.LabVIEW.Design;

public class RangeAdjusterToNameConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is RangeAdjuster rangeAdjuster)
		{
			return rangeAdjuster.Name;
		}
		return DependencyProperty.UnsetValue;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
