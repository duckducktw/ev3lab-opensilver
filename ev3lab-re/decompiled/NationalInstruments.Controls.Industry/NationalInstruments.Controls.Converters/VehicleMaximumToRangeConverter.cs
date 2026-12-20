using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace NationalInstruments.Controls.Converters;

public class VehicleMaximumToRangeConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		double? num = value as double?;
		if (num.HasValue && num.Value > 0.0)
		{
			return new Range<double>(0.0, num.Value);
		}
		return DependencyProperty.UnsetValue;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		Range<double>? range = value as Range<double>?;
		if (range.HasValue && range.Value.Maximum > 0.0)
		{
			return range.Value.Maximum;
		}
		return DependencyProperty.UnsetValue;
	}
}
