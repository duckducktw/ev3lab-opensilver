using System;
using System.Globalization;
using System.Windows.Data;

namespace NationalInstruments.Controls.Converters;

public class DoubleToScaledDouble : IValueConverter
{
	public double ScaleFactor { get; set; }

	public DoubleToScaledDouble()
	{
		ScaleFactor = 1.0;
	}

	public DoubleToScaledDouble(double factor)
	{
		ScaleFactor = factor;
	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		double num = (double)value;
		return num * ScaleFactor;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		double num = (double)value;
		return num / ScaleFactor;
	}
}
